import { CommonModule, NgFor } from '@angular/common';
import { Component, OnInit, QueryList, ViewChildren } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Card } from 'src/app/models/models';
import { ApiService } from 'src/app/services/api.service';
import { CardPowersDisplayComponent } from '../card-powers-display/card-powers-display.component';

@Component({
  selector: 'app-card-shuffle',
  standalone: true,
  imports: [CommonModule, FormsModule, NgFor, CardPowersDisplayComponent],
  templateUrl: './card-shuffle.component.html',
  styleUrl: './card-shuffle.component.css'
})
export class CardShuffleComponent implements OnInit {

  cards: Card[] = [];
  sortedCards: Card[] = [];
  sortField: string = 'attack';
  sortOrder: string = 'desc';
  @ViewChildren(CardPowersDisplayComponent) powerDisplays!: QueryList<CardPowersDisplayComponent>;
  
  constructor(public router: Router, public apiService: ApiService, private route: ActivatedRoute) { }
  
    async ngOnInit() {
    const mode = this.route.snapshot.data['mode'];
    if (mode === 'all') {
      this.cards = await this.apiService.getAllCards();
    } else if (mode === 'player') {
      this.cards = await this.apiService.getPlayersCards();
    }
    this.sortCards();
    console.log(this.cards)
  }


  async sortCards() {
    this.sortedCards = [...this.cards].sort((a: any, b: any) => {
      const va = a[this.sortField];
      const vb = b[this.sortField];
      if (typeof va === 'string') {
        return this.sortOrder === 'asc' ? va.localeCompare(vb) : vb.localeCompare(va);
      }
      return this.sortOrder === 'asc' ? va - vb : vb - va;
    });
  }

  onCardClick(card: Card) {
    const targetPowers = card.cardPowers || card.powers;
    if (!targetPowers || targetPowers.length === 0) {
      return;
    }

    const powerDisplay = this.powerDisplays.find(display => display.powers === targetPowers);
    if (powerDisplay) {
      powerDisplay.triggerPowerAnimation();
    }
  }
}
