import { FakerService } from './../services/faker.service';
import { Component, inject, OnInit } from '@angular/core';
import { MatchData, PlayerData } from '../models/models';
import { MatchService } from './../services/match.service';
import { ActivatedRoute, Router } from '@angular/router';
import { ApiService } from '../services/api.service';
import { HealthComponent } from './health/health.component';
import { MatButtonModule } from '@angular/material/button';
import { PlayerhandComponent } from './playerhand/playerhand.component';
import { EnemyhandComponent } from './enemyhand/enemyhand.component';
import { BattlefieldComponent } from './battlefield/battlefield.component';
import { EventDebuggerService } from '../services/event-debugger.service';
import { HubService } from '../services/hub.service';
import { MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { VictoryDialogComponent } from './victory-dialog.component';
import { DefeatDialogComponent } from './defeat-dialog.component';
import { DialogRef } from '@angular/cdk/dialog';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-match',
  templateUrl: './match.component.html',
  styleUrls: ['./match.component.css'],
  standalone: true,
  imports: [BattlefieldComponent, EnemyhandComponent, PlayerhandComponent, MatButtonModule, HealthComponent, MatDialogModule]
})
export class MatchComponent implements OnInit {

  readonly dialog = inject(MatDialog);
  private endMatchSubscription!: Subscription;

  constructor(private eventDebuggerService: EventDebuggerService, private route: ActivatedRoute, public router: Router, public matchService: MatchService, public apiService: ApiService, public faker: FakerService, public hubService: HubService) { }

  async ngOnInit() {
    let matchId: number = parseInt(this.route.snapshot.params["id"]);

    this.endMatchSubscription = this.matchService.endMatch$.subscribe(winningPlayerId => {
      this.endMatch();
    });

    if (!Number.isNaN(matchId) && matchId > 0) {
      // Ne rejoin que si on n'a pas déjà les données du match courant
      const currentMatchId = this.matchService.matchData?.match?.id;
      if (currentMatchId !== matchId) {
        await this.hubService.rejoinMatch(matchId);
      }
      return;
    }
    if(this.matchService.matchData == null) {
      console.log("The match data was null, so we'll call the Hub to joinMatch");
      await this.hubService.joinMatch(() => {
        console.log("Joining match is done");
      });
    }
  }

  ngOnDestroy() {
    if (this.endMatchSubscription) {
      this.endMatchSubscription.unsubscribe();
    }
  }

  async endTurn() {
    await this.hubService.endTurn();
  }

  async surrender() {
    await this.hubService.surrender();
    const ref = this.dialog.open(DefeatDialogComponent);
    ref.afterClosed().subscribe(result => {
      this.router.navigate(['/'])
    });
  }

  endMatch() {
    // Vérifier la victoire AVANT de vider les données du matchService
    const isWin = this.isVictory();
    this.matchService.clearMatch();
    
    const dialogComponent = isWin ? VictoryDialogComponent : DefeatDialogComponent;
    
    const ref = this.dialog.open(dialogComponent);
    ref.afterClosed().subscribe(result => {
      this.router.navigate(['/'])
    });
  }

  isVictory() {
    if (this.matchService.matchData?.winningPlayerId)
      return this.matchService.matchData!.winningPlayerId === this.matchService.playerData!.playerId;
    // Si l'adversaire a abandonné, c'est une victoire
    if (this.matchService.opponentSurrendered)
      return true;
    else
      return false;
  }

  isMatchCompleted() {
    return this.matchService.matchData?.match.isMatchCompleted;
  }
}
