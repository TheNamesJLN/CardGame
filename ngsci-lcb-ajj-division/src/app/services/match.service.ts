import { Card, MatchData, MatchEvent, PlayableCard } from 'src/app/models/models';
import { PlayerData } from '../models/models';
import { Injectable } from '@angular/core';
import { Match } from '../models/models';
import { FakerService } from './faker.service';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MatchService {
  match: Match | null = null;
  matchData: MatchData | null = null;
  currentPlayerId: number = -1;

  playerData: PlayerData | undefined;
  adversaryData: PlayerData | undefined;

  opponentSurrendered: boolean = false;
  isCurrentPlayerTurn: boolean = false;

  private endMatchSubject = new Subject<number>();
  endMatch$ = this.endMatchSubject.asObservable();

  constructor(public faker: FakerService) { }

  clearMatch() {
    this.match = null;
    this.matchData = null;
    this.playerData = undefined;
    this.adversaryData = undefined;
    this.opponentSurrendered = false;
    this.isCurrentPlayerTurn = false;
  }

  playTestMatch(cards: Card[]) {
    let matchData: MatchData = this.faker.createFakeMatchData(cards);

    // Le joueur B est celui qui commence à jouer en premier. Pour le test, on est le joueur B.
    this.playMatch(matchData, matchData.playerB.id);
    return matchData;
  }

  playMatch(matchData: MatchData, currentPlayerId: number) {
    this.matchData = matchData;
    this.match = matchData.match;
    this.currentPlayerId = currentPlayerId;

    if (this.match.playerDataA.playerId == this.currentPlayerId) {
      this.playerData = this.match.playerDataA!;
      this.playerData.playerName = matchData.playerA.name;
      this.adversaryData = this.match.playerDataB!;
      this.adversaryData.playerName = matchData.playerB.name;
      this.isCurrentPlayerTurn = this.match.isPlayerATurn;
    }
    else {
      this.playerData = this.match.playerDataB!;
      this.playerData.playerName = matchData.playerB.name;
      this.adversaryData = this.match.playerDataA!;
      this.adversaryData.playerName = matchData.playerA.name;
      this.isCurrentPlayerTurn = !this.match.isPlayerATurn;
    }
    this.playerData.maxhealth = this.playerData.health;
    this.adversaryData.maxhealth = this.adversaryData.health;

    // Ensure battlefield does not contain cards already in graveyard (server may have moved them)
    this.syncBattlefieldWithGraveyards();
  }

  // La méthode qui passe à travers l'arbre d'évènements reçu par le serveur
  // Utiliser pour mettre les données à jour et jouer les animations
  async applyEvent(event: any) {
    console.log("ApplyingEvent: " + event.eventType);

    switch (event.eventType) {
      case "StartMatch": {
        await new Promise(resolve => setTimeout(resolve, 1000));
        break;
      }

      case "GainMana": {
        const playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          playerData.mana += event.mana;
        }
        break;
      } 

      case "PlayerStartTurn": {
        break;
      }

      case "PlayerEndTurn": {
        if (this.match) {
          this.match.isPlayerATurn = !this.match.isPlayerATurn;
          this.isCurrentPlayerTurn = event.playerId != this.currentPlayerId;
        }
        break;
      }

      case "PlayCard": {
        const playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          // 1. Déduire le coût en mana de la carte jouée (Alex a fait)
          playerData.mana -= event.manaCost;

          // 2. Déplacer la carte de la main vers le champ de bataille
          this.moveCard(playerData.hand, playerData.battleField, event.playableCardId);

          // Si la carte jouée est un sort, animer l'activation avant d'appliquer les sous-événements
          const movedCard = playerData.battleField.find(c => c.id == event.playableCardId);
          const isSpell = (event.isSpell === true) || (movedCard?.card?.isSpell === true);

          if (isSpell && movedCard) {
            (event as any)._isSpell = true;
            movedCard.showPowerIcon = true;
            movedCard.isActivated = true;
            movedCard.isMoving = true;
            // courte animation d'activation avant d'exécuter les sous-événements (dégâts)
            await new Promise(resolve => setTimeout(resolve, 300));
            movedCard.isMoving = false;
            // garder l'icône affichée pendant l'effet
          }

          // 3. Optionnel: Ajouter un petit délai pour laisser l'animation se jouer (à voir)
          //await new Promise(resolve => setTimeout(resolve, 250));
          
          console.log(`Le joueur ${event.playerId} a joué la carte ${event.playableCardId}`);
        }
        break;
      }
      case "DrawCard": {
        let playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          this.moveCard(playerData.cardsPile, playerData.hand, event.playableCardId);
          await new Promise(resolve => setTimeout(resolve, 250));
          console.log("le joueur avec l'id " + this.currentPlayerId + " a " + playerData.hand.length + " cartes")
        }
        break;
      }
      case "Combat":{
        break;
      }
      case "CardActivation":{
        let playerData = this.getPlayerData(event.playerId);
        if(playerData) {
          let activatedCard = playerData.battleField.find(c => c.id == event.playableCardId);
          if (activatedCard) {
            // Marquer la carte comme activée et produire une petite animation
            activatedCard.isActivated = true;
            activatedCard.isMoving = true;

            // Montrer l'icône des pouvoirs
            activatedCard.showPowerIcon = true;

            // Animation de mouvement court
            await new Promise(resolve => setTimeout(resolve, 300));
            activatedCard.isMoving = false;

            // Laisser l'icône affichée ~1s
            await new Promise(resolve => setTimeout(resolve, 1000));
            activatedCard.showPowerIcon = false;

            // On peut laisser isActivated quelques instants puis l'enlever
            activatedCard.isActivated = false;
          }
        }
        break;
      }
      case "Heal":{
        break;
      }
      case "CardHeal":{
        let playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          let card = playerData.battleField.find(c => c.id == event.playableCardId);
          if(card) {
            card.health += event.value;
          }
        }
        break;
      }
      case "Thorns":{
        break;
      }
      case "Attack":{
         const playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          const attacker = playerData.battleField.find(c => c.id == event.playableCardId);
          if(attacker) {
            // Animation d'attaque: la carte s'avance puis revient.
            // (Le rendu se fait côté component via une classe CSS/animation sur isAttacking.)
            attacker.isAttacking = true;
            attacker.isMoving = true;
            await new Promise(resolve => setTimeout(resolve, 300));
            attacker.isMoving = false;
            attacker.isAttacking = false;
          }
        }
        break;
      }
      case "Backstab":{
        break;
      }
      case "FirstStrike":{
        break;
      }
      case "CardDamage":{
        let playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          let card = playerData.battleField.find(c => c.id == event.playableCardId);
          if(card) {
            card.isDamaged = true;
            card.health -= event.damage;
            if(card.health <= 0) {
              card.health = 0;
            }
            await new Promise(resolve => setTimeout(resolve, 220));
            card.isDamaged = false;
            await this.ensureCardDeath(card.id);
          }
        }
        break;
      }

      case "Poison": {
        // Server sends a PoisonEvent (may contain child CardDamage events).
        const resP = this.findPlayableCard(event.playableCardId);
        if (resP.card) {
          const poisonCard = resP.card;
          // visual pulse
          poisonCard.isMoving = true;
          setTimeout(() => { poisonCard.isMoving = false; }, 220);
          // if server provides status/value info, update statuses
          if (event.statusId || event.status || event.value !== undefined) {
            poisonCard.statuses = poisonCard.statuses || [];
            const statusId = event.statusId ?? event.status?.id ?? 0;
            const existing = poisonCard.statuses.find((s) => s.statusId == statusId);
            if (existing) {
              const old = existing.value;
              const neu = event.value ?? old;
              existing._delta = neu - old;
              existing.value = neu;
              if (event.status) existing.status = event.status;
              existing._justChanged = true;
              setTimeout(() => { existing._justChanged = false; existing._delta = 0; }, 800);
            } else {
              const initial = event.value ?? 0;
              const added = { statusId: statusId, value: initial, status: event.status, _justChanged: true, _delta: initial } as any;
              poisonCard.statuses.push(added);
              setTimeout(() => { added._justChanged = false; added._delta = 0; }, 800);
            }
          }
        }
        break;
      }

      case "Stunned": {
        // Server sends StunnedEvent; update UI badges if info provided
        const resS = this.findPlayableCard(event.playableCardId);
        if (resS.card) {
          const stunnedCard = resS.card;
          stunnedCard.isMoving = true;
          setTimeout(() => { stunnedCard.isMoving = false; }, 220);
          if (event.statusId || event.status || event.value !== undefined) {
            stunnedCard.statuses = stunnedCard.statuses || [];
            const statusId = event.statusId ?? event.status?.id ?? 0;
            const existing = stunnedCard.statuses.find((s) => s.statusId == statusId);
            if (existing) {
              const old = existing.value;
              const neu = event.value ?? old;
              existing._delta = neu - old;
              existing.value = neu;
              if (event.status) existing.status = event.status;
              existing._justChanged = true;
              setTimeout(() => { existing._justChanged = false; existing._delta = 0; }, 800);
            } else {
              const initial = event.value ?? 0;
              const added = { statusId: statusId, value: initial, status: event.status, _justChanged: true, _delta: initial } as any;
              stunnedCard.statuses.push(added);
              setTimeout(() => { added._justChanged = false; added._delta = 0; }, 800);
            }
          }
        }
        break;
      }

      case "PoisonTick":
      case "StatusTick": {
        // Apply damage from a status tick (e.g., poison on a card)
        const res = this.findPlayableCard(event.playableCardId);
        if (res.card) {
          // small damage animation
          res.card.isMoving = true;
          res.card.isDamaged = true;
          await new Promise((resolve) => setTimeout(resolve, 220));
          res.card.isMoving = false;
          const dmg = event.damage ?? event.value ?? 0;
          res.card.health -= dmg;
          if (res.card.health <= 0) res.card.health = 0;
          res.card.isDamaged = false;
          await this.ensureCardDeath(res.card.id);
        } else if (event.playerId) {
          const pd = this.getPlayerData(event.playerId);
          if (pd) pd.health -= (event.damage ?? event.value ?? 0);
        }
        break;
      }

      case "StunnedDecrement": {
        // reduce stunned counter on a card
        const res = this.findPlayableCard(event.playableCardId);
        if (res.card && res.card.statuses) {
          const statusId = event.statusId ?? event.status?.id;
          const existing = res.card.statuses.find((s) => s.statusId == statusId);
          if (existing) {
            const old = existing.value;
            const neu = event.value ?? (old - 1);
            existing.value = neu;
            existing._delta = neu - old;
            existing._justChanged = true;
            setTimeout(() => { existing._justChanged = false; existing._delta = 0; }, 800);
          }
        }
        break;
      }

      case "Chaos": {
        // visual update: stats inversion or changes sent by server
        const res = this.findPlayableCard(event.playableCardId);
        if (res.card) {
          // if server provided new attack/defense values, apply them
          if (event.attack !== undefined) {
            res.card.card.attack = event.attack;
          }
          if (event.defense !== undefined) {
            res.card.health = event.defense;
            if (res.card.health <= 0) res.card.health = 0;
          }
          // small flash animation
          res.card.isMoving = true;
          await new Promise((resolve) => setTimeout(resolve, 250));
          res.card.isMoving = false;
          if (res.card.health <= 0) await this.ensureCardDeath(res.card.id);
        }
        break;
      }

      case "Earthquake": {
        // affectedCards: [{playableCardId, damage}, ...]
        if (event.affectedCards && Array.isArray(event.affectedCards)) {
          for (const ac of event.affectedCards) {
            const res = this.findPlayableCard(ac.playableCardId);
            if (res.card) {
              res.card.isMoving = true;
              res.card.isDamaged = true;
              await new Promise((resolve) => setTimeout(resolve, 220));
              res.card.isMoving = false;
              const dmg = ac.damage ?? ac.value ?? 0;
              res.card.health -= dmg;
              if (res.card.health <= 0) res.card.health = 0;
              res.card.isDamaged = false;
              await this.ensureCardDeath(res.card.id);
            }
          }
        }
        break;
      }

      case "RandomPain": {
        // target could be playableCardId or affectedCards[0]
        let targetId = event.playableCardId ?? event.targetPlayableCardId;
        if (!targetId && event.affectedCards && event.affectedCards.length) targetId = event.affectedCards[0].playableCardId;
        if (targetId) {
          const res = this.findPlayableCard(targetId);
          if (res.card) {
            res.card.isMoving = true;
            res.card.isDamaged = true;
            await new Promise((resolve) => setTimeout(resolve, 220));
            res.card.isMoving = false;
            const dmg = event.damage ?? event.value ?? (event.affectedCards && event.affectedCards[0]?.damage) ?? 0;
            res.card.health -= dmg;
            if (res.card.health <= 0) res.card.health = 0;
            res.card.isDamaged = false;
            await this.ensureCardDeath(res.card.id);
          }
        }
        break;
      }

      case "CardDeath":{
        let playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          const card = playerData.battleField.find(c => c.id == event.playableCardId);
          if (card) {
            // Petite animation de mort
            card.isMoving = true;
            await new Promise(resolve => setTimeout(resolve, 300));

            // Déplacer vers le cimetière (graveyard)
            this.moveCard(playerData.battleField, playerData.graveyard, event.playableCardId);

            const gCard = playerData.graveyard.find(c => c.id == event.playableCardId);
            if (gCard) {
              gCard.isMoving = false;
              gCard.showPowerIcon = false;
              gCard.isActivated = false;
            }
          }
        }
        break;
      }
      case "PlayerDamage":{
        const playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          playerData.health -= event.damage;
        }
        break;
      }
      
      case "PlayerDeath":{
        const playerData = this.getPlayerData(event.playerId);
        if (playerData) {
          playerData.health = 0;
        }
        break;
      }
      case "EndMatch": {
        this.matchData!.winningPlayerId = event.winningPlayerId;
        this.match!.isMatchCompleted = true;
        this.endMatchSubject.next(event.winningPlayerId);
        break;
      }
    }
    if (event.events) {
      for (let e of event.events) {
        await this.applyEvent(e);
      }
    }

    // Si cet event est un PlayCard de type Spell, déplacer la carte vers le graveyard
    if ((event as any)._isSpell) {
      const res = this.findPlayableCard(event.playableCardId);
      if (res.card && res.owner) {
        // animation de mouvement puis déplacement
        res.card.isMoving = true;
        await new Promise(resolve => setTimeout(resolve, 300));
        res.card.isMoving = false;
        this.moveCard(res.owner.battleField, res.owner.graveyard, event.playableCardId);
        const gCard = res.owner.graveyard.find((c) => c.id == event.playableCardId);
        if (gCard) {
          gCard.isMoving = false;
          gCard.showPowerIcon = false;
          gCard.isActivated = false;
        }
      }
    }
    // Après chaque event, resynchroniser au cas où le serveur a déjà ajouté des cartes au graveyard
    this.syncBattlefieldWithGraveyards();
  }

  // Crée un StartMatchEvent avec les DrawCard alternés et un PlayerStartTurn
  // createStartMatchEvent(): any {
  //   if (!this.match) return null;

  //   let startingPlayerData = this.match.isPlayerATurn ? this.match.playerDataA : this.match.playerDataB;
  //   let otherPlayerData = this.match.isPlayerATurn ? this.match.playerDataB : this.match.playerDataA;

  //   let subEvents: any[] = [];

  //   // Pioche alternée : 2 cartes chacun (celui qui commence pioche en premier)
  //   const drawCount = 2;
  //   for (let i = 0; i < drawCount; i++) {
  //     if (startingPlayerData.cardsPile.length > i) {
  //       subEvents.push({
  //         eventType: "DrawCard",
  //         playerId: startingPlayerData.playerId,
  //         playableCardId: startingPlayerData.cardsPile[i].id
  //       });
  //     }
  //     if (otherPlayerData.cardsPile.length > i) {
  //       subEvents.push({
  //         eventType: "DrawCard",
  //         playerId: otherPlayerData.playerId,
  //         playableCardId: otherPlayerData.cardsPile[i].id
  //       });
  //     }
  //   }

  //   // PlayerStartTurn pour le joueur qui commence
  //   subEvents.push(this.createPlayerStartTurnEvent(startingPlayerData.playerId, drawCount));

  //   return {
  //     eventType: "StartMatch",
  //     events: subEvents
  //   };
  // }

  // // Crée un PlayerStartTurnEvent avec les sous-événements GainMana et DrawCard
  // createPlayerStartTurnEvent(playerId: number, cardsAlreadyDrawn: number = 0): any {
  //   let playerData = this.getPlayerData(playerId);
  //   let subEvents: any[] = [];

  //   if (playerData) {
  //     // Sous-événement GainMana
  //     subEvents.push({
  //       eventType: "GainMana",
  //       playerId: playerId,
  //       mana: playerData.mana,
  //     });

  //     // Sous-événement DrawCard : pioche la prochaine carte disponible
  //     // On saute les cartes déjà piochées lors du StartMatch
  //     if (playerData.cardsPile.length > cardsAlreadyDrawn) {
  //       subEvents.push({
  //         eventType: "DrawCard",
  //         playerId: playerId,
  //         playableCardId: playerData.cardsPile[cardsAlreadyDrawn].id,
  //       });
  //     }
  //   }

  //   return {
  //     eventType: "PlayerStartTurn",
  //     playerId: playerId,
  //     events: subEvents
  //   };
  // }

  // Obtenir le PlayerData d'un match à partir de l'Id du Player
  getPlayerData(playerId: any): PlayerData | null {
    if (this.match) {
      if (playerId == this.match.playerDataA.playerId)
        return this.match.playerDataA;
      else if (playerId == this.match.playerDataB.playerId)
        return this.match.playerDataB;
    }
    return null;
  }

  // Cherche une carte jouable (battlefield) dans les deux joueurs à partir de son id
  private findPlayableCard(playableCardId: any): { card?: PlayableCard; owner?: PlayerData } {
    if (!this.match) return {};
    const a = this.match.playerDataA.battleField.find((c) => c.id == playableCardId);
    if (a) return { card: a, owner: this.match.playerDataA };
    const b = this.match.playerDataB.battleField.find((c) => c.id == playableCardId);
    if (b) return { card: b, owner: this.match.playerDataB };
    return {};
  }

  // Déplace une carte d'un array à l'autre
  moveCard(src: PlayableCard[], dst: PlayableCard[], playableCardId: any) {
    let playableCard = src.find(c => c.id == playableCardId);

    if (playableCard != undefined) {
      let index = src.findIndex(c => c.id == playableCardId);
      // Retire l'élément de l'array
      src.splice(index, 1);
      dst.push(playableCard);
    }
  }

  // Vérifie si une carte est morte (health <= 0) et la déplace vers le graveyard avec animation
  private async ensureCardDeath(playableCardId: any) {
    const res = this.findPlayableCard(playableCardId);
    if (res.card && res.owner) {
      if (res.card.health <= 0) {
        res.card.isMoving = true;
        await new Promise((resolve) => setTimeout(resolve, 300));
        this.moveCard(res.owner.battleField, res.owner.graveyard, playableCardId);
        const gCard = res.owner.graveyard.find((c) => c.id == playableCardId);
        if (gCard) {
          gCard.isMoving = false;
          gCard.showPowerIcon = false;
          gCard.isActivated = false;
        }
      }
    }
  }

  // Synchronise le battlefield avec les graveyards serveur : si une carte est déjà en graveyard,
  // la retirer du battlefield pour garder l'UI cohérente.
  private syncBattlefieldWithGraveyards() {
    if (!this.match) return;
    const players = [this.match.playerDataA, this.match.playerDataB];
    for (const p of players) {
      if (!p) continue;
      const graveIds = new Set((p.graveyard || []).map(c => c.id));
      p.battleField = (p.battleField || []).filter(c => !graveIds.has(c.id));
    }
  }
}
