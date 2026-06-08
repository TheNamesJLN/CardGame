import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { MatchComponent } from './match/match.component';
import { WelcomeComponent } from './components/welcome/welcome.component';
import { EventDebuggerComponent } from './components/event-debugger/event-debugger.component';
import { MagasinComponent } from './components/magasin/magasin.component';
import { MesCartesComponent } from './components/mes-cartes/mes-cartes.component';
import { CardShuffleComponent } from './components/card-shuffle/card-shuffle.component';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { DecksComponent } from './components/mes-decks/mes-decks.component';

const routes: Routes = [
  {
    path: 'event-debugger',
    component: EventDebuggerComponent,
  },
  { path: 'match/:id', component: MatchComponent },
  {
    path: '', component: HomeComponent, children: [
      { path: '', component: WelcomeComponent },
    ]
  },
  { path: 'magasin', component: MagasinComponent, children: [
      { path: 'all', component: CardShuffleComponent, data: { mode: 'all' } },
    ] },
  { path: 'mesCartes', component: MesCartesComponent, children: [
      { path: 'player', component: CardShuffleComponent, data: { mode: 'player' } },
    ] },
  
  { path: 'mesDecks', component: DecksComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: '**', redirectTo: '/' },

];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
