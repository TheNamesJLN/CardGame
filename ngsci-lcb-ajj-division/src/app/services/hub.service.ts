import { inject, Injectable } from '@angular/core';
import { MatchService } from './match.service';
import { Router } from '@angular/router';
import * as signalR from '@microsoft/signalr';
import { MatchData } from '../models/models';
import { MatDialog } from '@angular/material/dialog';
import { VictoryDialogComponent } from '../match/victory-dialog.component';

@Injectable({
  providedIn: 'root'
})
export class HubService {

  serverUrl = "https://localhost:7179/";
  private hubConnection?: signalR.HubConnection;
  isConnected: boolean = false;
  isWaiting: boolean = false;

  private callback: Function | null = null;
  
 readonly dialog = inject(MatDialog);
  constructor(private matchService: MatchService, private router: Router) { }

  private getAuthToken(): string {
    const token = sessionStorage.getItem('authToken') ?? '';
    return token.toLowerCase().startsWith('bearer ') ? token.slice(7).trim() : token.trim();
  }

  

    async connectToHub(): Promise<signalR.HubConnection> {
    // Si la connexion existe déjà, la retourner
    if (this.hubConnection) {
      return this.hubConnection;
    }

    // Sinon, créer la connexion
    this.hubConnection =
      new signalR.HubConnectionBuilder()
        .withUrl(this.serverUrl + 'matchHub', {
          accessTokenFactory: () => this.getAuthToken()
        })
        .build();

    // Listeners ici

    // MatchStarted
    this.hubConnection.on('MatchStarted', (matchData: MatchData, playerId: number) => {
      console.log('MatchStarted reçu: ', matchData, playerId);
      this.matchService.playMatch(matchData, playerId);
      this.isWaiting = false;

      const targetUrl = '/match/' + matchData.match.id;
      if(this.callback != null){
        // Cette méthode va être appelé pour que le dialogue se ferme
        this.callback();
      }
      if (this.router.url !== targetUrl) {
        this.router.navigate([targetUrl]);
      }
    });

    // ReceiveEvent
    this.hubConnection.on('ReceiveEvent', async (event: any) => {
      console.log('ReceiveEvent reçu (raw):', JSON.stringify(event));
      await this.matchService.applyEvent(event);
    });

    // OpponentSurrendered
    this.hubConnection.on('OpponentSurrendered', () => {
      console.log('OpponentSurrendered reçu');
      this.matchService.opponentSurrendered = true;
      if (this.matchService.match) {
        this.matchService.match.isMatchCompleted = true;
        const ref = this.dialog.open(VictoryDialogComponent);
        ref.afterClosed().subscribe(result => {
          this.router.navigate(['/'])
        });
      }
    });

    

    // Démarrer la connexion
    await this.hubConnection.start();
    this.isConnected = true;
    console.log("Connected to SignalR hub");

    return this.hubConnection;
  }

  // Invokes ici
  async joinMatch(callback:Function): Promise<void> {
    this.callback = callback;
    let connection = await this.connectToHub();
    this.isWaiting = true;
    await connection.invoke('JoinMatch');
    console.log('JoinMatch invoked');
  }

  async stopJoiningMatch(): Promise<void> {
    if(this.isWaiting){
      let connection = await this.connectToHub();
      await connection.invoke('StopJoiningMatch');
      this.isWaiting = false;
      console.log('StopJoiningMatch invoked');
    }
  }

  async endTurn(): Promise<void> {
    let connection = await this.connectToHub();
    await connection.invoke('EndTurn', this.matchService.matchData?.match.id);
    console.log('EndTurn envoyé');
  }

  async surrender(): Promise<void> {
    let connection = await this.connectToHub();
    await connection.invoke('Surrender', this.matchService.matchData?.match.id);
    console.log('Surrender envoyé');
    this.matchService.clearMatch();
    this.router.navigate(['/']);
  }

  async rejoinMatch(matchId: number) {
    let connection = await this.connectToHub();
    await connection.invoke('RejoinMatch', matchId);
    console.log('RejoinMatch invoked with matchId: ', matchId);
  }

  async playCard(playableCardId: number): Promise<void> {
    let connection = await this.connectToHub();
    if(this.matchService.isCurrentPlayerTurn && this.matchService.playerData!.mana >= this.matchService.playerData!.hand.find(c => c.id === playableCardId)?.card.cost!) {
      await connection.invoke('PlayCard', this.matchService.matchData?.match.id, playableCardId);
      console.log('PlayCard invoked with playableCardId:', playableCardId);
    }
  }

  async disconnect(): Promise<void> {
    if (!this.hubConnection) {
      this.isConnected = false;
      return;
    }
    
    try {
      await this.hubConnection.stop();
    } catch (error) {
      console.error('Error while disconnecting hub connection', error);
    } finally {
      this.hubConnection = undefined;
      this.isConnected = false;
    }
  }
}
