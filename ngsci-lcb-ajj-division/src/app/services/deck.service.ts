import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { lastValueFrom } from 'rxjs';
import { Deck, OwnedCard } from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class DeckService {
    serverUrl = "https://localhost:7179/";
    httpOptions = { headers: new HttpHeaders({ 'Content-Type': 'application/json' }) };

    constructor(public http: HttpClient) { }
    
    private getAuthToken(): string {
    const token = sessionStorage.getItem('authToken');
    if (!token) return '';
    return token.trim().toLowerCase().startsWith('bearer ') ? token.trim().slice(7).trim() : token.trim();
    } 

    async getPlayerDecks(): Promise<Deck[]> {
      const token = this.getAuthToken();
      const headers = new HttpHeaders({
        Authorization: `Bearer ${token}`
      });
      let result = await lastValueFrom(this.http.get<Deck[]>(this.serverUrl+'api/Deck/GetPlayerDecks', { headers }));
      return result;
    }
    
    async createDeck(name: string): Promise<Deck> {
      const token = this.getAuthToken();
      const headers = new HttpHeaders({
        Authorization: `Bearer ${token}`
      });
      return lastValueFrom(this.http.post<Deck>(this.serverUrl +'api/Deck/CreateDeck', { name}, { headers }));
    }

    async deleteDeck(id: number): Promise<boolean> {
      const token = this.getAuthToken();
      const headers = new HttpHeaders({
        Authorization: `Bearer ${token}`
      });
      return lastValueFrom(this.http.delete<boolean>(`${this.serverUrl}api/Deck/${id}`, { headers }));
    }

    async updateDeck(deck: Deck): Promise<void> {
      return lastValueFrom(this.http.put<void>(`${this.serverUrl}api/Deck/${deck.id}`, deck, this.httpOptions));
    }

    async setCurrentDeck(id: number): Promise<boolean> {
      const token = this.getAuthToken();
      const headers = new HttpHeaders({
        Authorization: `Bearer ${token}`
      });
      return lastValueFrom(this.http.post<boolean>(`${this.serverUrl}api/Deck/SetCurrentDeck/${id}`, {}, { headers }));
    }

    async getAddableCards(deckId: number): Promise<OwnedCard[]> {
      const token = this.getAuthToken();
      const headers = new HttpHeaders({
        Authorization: `Bearer ${token}`
      });
      return lastValueFrom(this.http.get<OwnedCard[]>(`${this.serverUrl}api/Deck/GetAvailableCards/${deckId}`, { headers }));
    }

    async addCardToDeck(deckId: number, ownedCardId: number): Promise<boolean> {
      const token = this.getAuthToken();
      const headers = new HttpHeaders({
          Authorization: `Bearer ${token}`
        });
    const body = { deckId, ownedCardId };
  return lastValueFrom(this.http.post<boolean>(`${this.serverUrl}api/Deck/AddCardToDeck`, body, { headers }));
}

    async removeCardFromDeck(deckId: number, ownedCardId: number): Promise<void> {
      const token = this.getAuthToken();
      const headers = new HttpHeaders({
          Authorization: `Bearer ${token}`
        });
    const body = { deckId, ownedCardId };
      return lastValueFrom(this.http.delete<void>(`${this.serverUrl}api/Deck/RemoveCardFromDeck`, { body, headers }));
    }
}