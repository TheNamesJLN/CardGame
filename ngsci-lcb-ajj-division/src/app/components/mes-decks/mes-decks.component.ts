import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DeckService } from 'src/app/services/deck.service';
import { CardPowersDisplayComponent } from '../card-powers-display/card-powers-display.component';
import { Deck, DeckCard, GameConfig, OwnedCard } from 'src/app/models/models';


@Component({
  selector: 'app-mes-decks',
  standalone: true,
  imports: [CommonModule, FormsModule, CardPowersDisplayComponent],
  templateUrl: './mes-decks.component.html',
  styleUrls: ['./mes-decks.component.css']
})
export class DecksComponent implements OnInit {

  decks: Deck[] = [];
  config: GameConfig = { maxDecks: 3, maxCardsPerDeck: 12 };

  newDeckName: string = '';
  showCreateForm: boolean = false;

  selectedDeck: Deck | null = null;
  addableCards: OwnedCard[] = [];
  sortField: 'attack' | 'health' | 'cost' = 'attack';
  sortOrder: 'asc' | 'desc' = 'desc';
  showCardPanel: boolean = false;

  errorMessage: string = '';
  successMessage: string = '';

  constructor(private deckService: DeckService) {}

  ngOnInit(): void {
    this.getDecks();
  }

  async getDecks(): Promise<void> {
    try {
      this.decks = await this.deckService.getPlayerDecks();
      console.log(this.decks);
    } catch {
      this.showError('Impossible de charger les decks.');
    }
  }

  get canCreateDeck(): boolean {
    return this.decks.length < this.config.maxDecks;
  }

  toggleCreateForm(): void {
    this.showCreateForm = !this.showCreateForm;
    this.newDeckName = '';
    this.clearMessages();
  }

  async createDeck(): Promise<void> {
    const name = this.newDeckName.trim();
    if (!name) { this.showError('Veuillez écrire un nom.'); return; }
    if (!this.canCreateDeck) { this.showError(`Limite de ${this.config.maxDecks} decks atteinte.`); return; }

    try {
      const deck = await this.deckService.createDeck(name);
      this.decks.push(deck);
      this.newDeckName = '';
      this.showCreateForm = false;
      this.showSuccess(`Deck "${deck.name}" créé.`);
    } catch {
      this.showError('Erreur lors de la création du deck.');
    }
  }

  deleteDeck(deck: Deck): void {
    if (deck.isCurrent) { this.showError('Impossible de supprimer le deck courant.'); return; }
    if (!confirm(`Supprimer le deck "${deck.name}" ?`)) return;

    // Remplacement asynchrone de deleteDeck pour déléguer au service
    this.deleteDeckAsync(deck);
  }

  // Remplacement asynchrone de deleteDeck pour déléguer au service
  async deleteDeckAsync(deck: Deck): Promise<void> {
    if (deck.isCurrent) { this.showError('Impossible de supprimer le deck courant.'); return; }
    if (!confirm(`Supprimer le deck "${deck.name}" ?`)) return;

    try {
      const ok = await this.deckService.deleteDeck(deck.id);
      if (!ok) { this.showError('Suppression refusée par le serveur.'); return; }
      this.decks = this.decks.filter(d => d.id !== deck.id);
      if (this.selectedDeck?.id === deck.id) {
        this.selectedDeck = null;
        this.showCardPanel = false;
      }
      this.showSuccess(`Deck supprimé.`);
    } catch {
      this.showError('Erreur lors de la suppression.');
    }
  }

  async makeCurrent(deck: Deck): Promise<void> {
    if (deck.isCurrent) return;
    try {
      await this.deckService.setCurrentDeck(deck.id);
      // Recharger la liste des decks pour refléter l'état côté serveur
      await this.getDecks();
      this.showSuccess(`"${deck.name}" est maintenant le deck courant.`);
    } catch {
      this.showError('Erreur lors du changement de deck courant.');
    }
  }

  openCardPanel(deck: Deck): void {
    this.selectedDeck = deck;
    this.showCardPanel = true;
    this.clearMessages();
    this.loadAddableCards(deck.id);
  }

  closeCardPanel(): void {
    this.showCardPanel = false;
    this.selectedDeck = null;
    this.addableCards = [];
  }

  async loadAddableCards(deckId: number): Promise<void> {
    try {
      const cards = await this.deckService.getAddableCards(deckId);
      this.addableCards = cards;
      this.sortAddableCards();
    } catch {
      this.showError('Impossible de charger les cartes.');
    }
  }

  get sortedAddableCards(): OwnedCard[] {
    return [...this.addableCards].sort((a, b) => {
      const av = (a.card as any)[this.sortField] as number;
      const bv = (b.card as any)[this.sortField] as number;
      return this.sortOrder === 'desc' ? bv - av : av - bv;
    });
  }

  sortAddableCards(): void { }

  get canAddCard(): boolean {
    if (!this.selectedDeck) return false;
    return this.selectedDeck.deckCards.length < this.config.maxCardsPerDeck;
  }

  async addCard(ownedCard: OwnedCard): Promise<void> {
    if (!this.selectedDeck) return;
    if (!this.canAddCard) { this.showError(`Limite de ${this.config.maxCardsPerDeck} cartes atteinte.`); return; }

    try {
      const ok = await this.deckService.addCardToDeck(this.selectedDeck.id, ownedCard.id);
      if (!ok) { this.showError('Le serveur a refusé l\'ajout de la carte.'); return; }
      this.selectedDeck!.deckCards.push({ id: 0, ownedCardId: ownedCard.id, ownedCard });
      this.addableCards = this.addableCards.filter(c => c.id !== ownedCard.id);
      this.showSuccess(`"${ownedCard.card.name}" ajoutée au deck.`);
    } catch {
      this.showError('Erreur lors de l\'ajout de la carte.');
    }
  }

  async removeCard(deckCard: DeckCard): Promise<void> {
    if (!this.selectedDeck) return;

    try {
      await this.deckService.removeCardFromDeck(this.selectedDeck.id, deckCard.ownedCardId);
      this.selectedDeck!.deckCards = this.selectedDeck!.deckCards.filter(dc => dc.ownedCardId !== deckCard.ownedCardId);
      this.addableCards.push(deckCard.ownedCard);
      this.showSuccess(`Carte retirée du deck.`);
    } catch {
      this.showError('Erreur lors du retrait de la carte.');
    }
  }

  showError(msg: string): void {
    this.errorMessage = msg;
    this.successMessage = '';
    setTimeout(() => this.errorMessage = '', 4000);
  }

  showSuccess(msg: string): void {
    this.successMessage = msg;
    this.errorMessage = '';
    setTimeout(() => this.successMessage = '', 3000);
  }

  clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }
}

