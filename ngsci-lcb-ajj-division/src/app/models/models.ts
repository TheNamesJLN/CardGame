export interface Player {
    id: number;
    name: string;
}

export interface CardPower {
    id: number;
    powerId: number;
    value: number;
}

function readPowerCollections(target: {
  powers?: CardPower[];
  cardPowers?: CardPower[];
}): CardPower[] {
  const cardPowers = target.cardPowers ?? target.powers ?? [];
  return [...cardPowers];
}

export function hasPower(target: {
  powers?: CardPower[];
  cardPowers?: CardPower[];
}, powerId: number): boolean {
  return readPowerCollections(target).some((power) => power.powerId === powerId);
}

export function getPowerValue(target: {
  powers?: CardPower[];
  cardPowers?: CardPower[];
}, powerId: number): number {
  return readPowerCollections(target).find((power) => power.powerId === powerId)?.value ?? 0;
}

export interface Power {
  id: number;
  name: string;
  description: string;
  iconURL?: string;
  IconURL?: string;
}

export interface Card {
    id: number;
    name: string;
    attack: number;
    health: number;
    cost: number;
    imageUrl: string;
    isSpell?: boolean;
    powers?: CardPower[];
    cardPowers?: CardPower[];
}

export interface MatchData {
    match: Match;
    playerA: Player;
    playerB: Player;
    winningPlayerId: number;
}

export interface Match {
    id: number;
    isMatchCompleted: boolean;
    isPlayerATurn: boolean;
    playerDataA: PlayerData;
    playerDataB: PlayerData;
}

export interface PlayableCard {
    id: number;
    card: Card;
    health: number;
    // Propriétés optionnelles côté client pour l'UI/animations
    isActivated?: boolean;
    showPowerIcon?: boolean;
    isMoving?: boolean;
    isAttacking?: boolean;
    isDamaged?: boolean;
    // Statuts envoyés par l'API (ex: Poison, Stunned)
    statuses?: PlayableCardStatus[];
}

export interface PlayableCardStatus {
  statusId: number;
  value: number;
  status?: Status;
  // Client-only UI hints (transient)
  _justChanged?: boolean;
  _delta?: number;
}

export interface Status {
  id: number;
  name: string;
  description: string;
  iconURL?: string;
  // Some servers may use PascalCase 'IconURL' when serializing; accept both forms
  IconURL?: string;
}

export interface OwnedCard {
  id: number;
  cardId: number;
  card: Card;
  playerId: number;
}

export interface DeckCard {
  id: number;
  ownedCardId: number;
  ownedCard: OwnedCard;
}

export interface Deck {
  id: number;
  name: string;
  playerID: number;
  isCurrent: boolean;
  deckCards: DeckCard[];
}

//TEST POUR LE MAX NB DE DECKS ET DE CARTES DANS UN DECK, A CHANGER
export interface GameConfig {
  maxDecks: number;
  maxCardsPerDeck: number;
}

export interface PlayerData {
    id: number;
    health: number;
    maxhealth: number;
    mana: number;
    playerId: number;
    playerName: string;
    cardsPile: PlayableCard[];
    hand: PlayableCard[];
    battleField: PlayableCard[];
    graveyard: PlayableCard[];
}

export interface MatchEvent {
    eventType: string;
    events: MatchEvent[];
}
