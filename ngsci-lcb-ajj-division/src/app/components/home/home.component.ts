import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { MatchService } from '../../services/match.service';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { Dialog } from '@angular/cdk/dialog';
import { timer } from 'rxjs';
import { DialogComponent } from './dialog.component';
import { ActivatedRoute } from '@angular/router';
import { HubService } from '../../services/hub.service';
import { ApiService } from '../../services/api.service';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css'],
  standalone: true,
  imports: [MatButtonModule, RouterOutlet, CommonModule, MatDialogModule]
})
export class HomeComponent implements OnInit {

  readonly dialog = inject(MatDialog);
  constructor(
    public router: Router,
    public match: MatchService,
    public hubService: HubService,
    private apiService: ApiService,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit() {
      if (!this.isLogged()) {
      this.router.navigate(["/login"]);
    }
  }

  isLogged(): boolean {
    const token = sessionStorage.getItem('authToken');
    return !!token && token !== 'undefined' && token !== 'null';
  }

  async joinMatch() {
    const playerId = sessionStorage.getItem('playerId');
    console.log("Joining match with playerId: " + playerId);
    if (playerId) {
      const ref = this.dialog.open(DialogComponent);

      // Quand la fenêtre est fermée
      ref.afterClosed().subscribe(async () => {
        // Dans la logique de stopJoiningMatch, on ne le fait que si l'on n'a pas encore été ajouté dans un match
        await this.hubService.stopJoiningMatch();
        ref.close();
      });

      await this.hubService.joinMatch(() => {
        ref.close();
      });  
    }
  }

    async testPrivateData() {
    try {
      const result = await this.apiService.getPrivateData();
      const message = result.length > 0 ? result.join(', ') : 'No values returned.';
      this.snackBar.open(`PrivateData: ${message}`, 'OK', { duration: 5000 });
    } catch (error) {
      const httpError = error as HttpErrorResponse;
      const backendMessage = typeof httpError.error === 'string'
        ? httpError.error
        : JSON.stringify(httpError.error ?? {});
      const message = httpError.status === 401 || httpError.status === 403
        ? `Unauthorized (${httpError.status}): ${backendMessage}`
        : `PrivateData failed (${httpError.status}): ${backendMessage}`;
      this.snackBar.open(message, 'OK', { duration: 5000 });
    }
  }
   myCards() {
    this.router.navigate(['/mesCartes/player']);
    }
    shop() {
        this.router.navigate(['/magasin/all']);
    }
    myDecks() {
      this.router.navigate(['/mesDecks'])
    }

}

 
