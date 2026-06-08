import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { lastValueFrom } from 'rxjs';
import { Card } from '../models/models';

export interface RegisterRequest {
  Username: string;
  Email: string;
  Password: string;
  PasswordConfirm: string;
}

export interface LoginRequest {
  Username: string;
  Password: string;
}

export interface LoginSuccessResponse {
  Token?: string;
  PlayerId?: number;
  PlayerName?: string;
  token?: string;
  playerId?: number;
  playerName?: string;
}


@Injectable({
  providedIn: 'root'
})
export class ApiService {

  serverUrl = "https://localhost:7179/";
  //serverUrl = "http://localhost:5276/";

  constructor(public http: HttpClient) { }

  private toNumber(...values: any[]): number {
    for (const value of values) {
      if (value === null || value === undefined) {
        continue;
      }
      const parsed = Number(value);
      if (!Number.isNaN(parsed)) {
        return parsed;
      }
    }
    return 0;
  }

  private normalizeCardPowers(raw: any): any[] {
    if (!raw || !Array.isArray(raw)) {
      return [];
    }

    return raw.map((power: any) => ({
      id: this.toNumber(power?.id, power?.Id),
      powerId: this.toNumber(power?.powerId, power?.PowerId),
      value: this.toNumber(power?.value, power?.Value)
    }));
  }

  private resolveServerUrl(path: string): string {
    const trimmedPath = path.trim();
    if (!trimmedPath) {
      return '';
    }

    if (/^https?:\/\//i.test(trimmedPath)) {
      return trimmedPath;
    }

    return `${this.serverUrl}${trimmedPath.replace(/^\/+/, '')}`;
  }

  private resolveCardImageUrl(rawCard: any, cardName: string): string {
    const providedUrl = rawCard?.imageUrl ?? rawCard?.ImageUrl ?? rawCard?.imageURL ?? rawCard?.ImageURL;
    if (typeof providedUrl === 'string' && providedUrl.trim().length > 0) {
      return this.resolveServerUrl(providedUrl);
    }

    const normalizedName = cardName.trim().toLowerCase();
    if (normalizedName === 'earthquake') {
      return this.resolveServerUrl('assets/Earthquake/Earthquake.png');
    }
    if (normalizedName === 'random pain' || normalizedName === 'randompain') {
      return this.resolveServerUrl('assets/RandomPain/RandomPain.png');
    }

    return '';
  }

  private normalizeCard(rawCard: any): Card {
    const powers = this.normalizeCardPowers(rawCard?.powers ?? rawCard?.Powers);
    const cardPowers = this.normalizeCardPowers(rawCard?.cardPowers ?? rawCard?.CardPowers);
    const name = rawCard?.name ?? rawCard?.Name ?? '';

    return {
      id: this.toNumber(rawCard?.id, rawCard?.Id),
      name,
      attack: this.toNumber(rawCard?.attack, rawCard?.Attack),
      health: this.toNumber(rawCard?.health, rawCard?.Health, rawCard?.defense, rawCard?.Defense),
      cost: this.toNumber(rawCard?.cost, rawCard?.Cost),
      imageUrl: this.resolveCardImageUrl(rawCard, name),
      isSpell: rawCard?.isSpell ?? rawCard?.IsSpell,
      powers,
      cardPowers
    };
  }

  private normalizeCards(payload: any[]): Card[] {
    if (!Array.isArray(payload)) {
      return [];
    }
    return payload.map((card) => this.normalizeCard(card));
  }

  async getAllCards(): Promise<Card[]> {
  const token = this.getAuthToken();
  const headers = new HttpHeaders({
    Authorization: `Bearer ${token}`
  });
  const result = await lastValueFrom(this.http.get<any[]>(this.serverUrl+'api/card/GetAllCards', { headers }));
  return this.normalizeCards(result);
}

  async getPlayersCards(): Promise<Card[]> {
  const token = this.getAuthToken();
  const headers = new HttpHeaders({
    Authorization: `Bearer ${token}`
  });
    const result = await lastValueFrom(this.http.get<any[]>(this.serverUrl+'api/card/GetPlayersCards', { headers }));
    return this.normalizeCards(result);
  }

  async registerUser(payload: RegisterRequest): Promise<LoginSuccessResponse> {
    return await lastValueFrom(
      this.http.post<LoginSuccessResponse>(this.serverUrl + 'api/Accounts/Register', payload)
    );
  }

  async loginUser(payload: LoginRequest): Promise<LoginSuccessResponse> {
    return await lastValueFrom(
      this.http.post<LoginSuccessResponse>(this.serverUrl + 'api/Accounts/Login', payload)
    );
  }

  //test endpoint pour verifier que le token est bien envoyé et valide pour les endpoints [Authorize]
  async getPrivateData(): Promise<string[]> {
    const token = this.getAuthToken();
    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return await lastValueFrom(
      this.http.get<string[]>(this.serverUrl + 'api/Accounts/PrivateData', { headers })
    );
  }

  private getAuthToken(): string {
  const token = sessionStorage.getItem('authToken');
  if (!token) return '';
  return token.trim().toLowerCase().startsWith('bearer ') ? token.trim().slice(7).trim() : token.trim();
  }
}
