import { Component } from '@angular/core';
import { MatchService } from './services/match.service';
import { Router, RouterOutlet, RouterLink } from '@angular/router';
import { HubService } from './services/hub.service';

import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-root',
  standalone: true,
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  imports: [
    MatToolbarModule,
    MatIconModule,
    MatChipsModule,
    RouterOutlet,
    RouterLink,
    MatButtonModule,
  ],
})
export class AppComponent {
  title = 'supercartesinfinies';

  constructor(public router: Router, public matchService: MatchService, private hubService: HubService) { }

  isLogged() {
    const token = sessionStorage.getItem('authToken');
    return !!token && token !== 'undefined' && token !== 'null';
  }

  getUsername() {
    return sessionStorage.getItem('playerName') ?? '';
  }

  async logout() {
    await this.hubService.disconnect();
    this.matchService.clearMatch();

    sessionStorage.removeItem('authToken');
    sessionStorage.removeItem('playerId');
    sessionStorage.removeItem('playerName');
    sessionStorage.removeItem('loginSuccess');

    await this.router.navigate(['/login']);
  }
}
