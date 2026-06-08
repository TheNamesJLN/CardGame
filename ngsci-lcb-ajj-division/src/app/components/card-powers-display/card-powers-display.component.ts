import { Component, Input, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { CardPower } from '../../models/models';
import { trigger, state, style, animate, transition } from '@angular/animations';

@Component({
  selector: 'app-card-powers-display',
  standalone: true,
  imports: [CommonModule, MatChipsModule, MatTooltipModule],
  templateUrl: './card-powers-display.component.html',
  styleUrls: ['./card-powers-display.component.css'],
  animations: [
    trigger('fadeIn', [
      state('hidden', style({ opacity: 0 })),
      state('visible', style({ opacity: 1 })),
      transition('hidden => visible', animate('500ms ease-in')),
      transition('visible => hidden', animate('500ms ease-out'))
    ])
  ]
})
export class CardPowersDisplayComponent implements OnInit, OnDestroy {
  @Input() powers: CardPower[] | undefined = [];
  
  showAnimation = false;
  currentAnimatingPowerIndex = 0;
  animationTimeouts: any[] = [];

  ngOnInit() {}

  ngOnDestroy() {
    this.animationTimeouts.forEach(timeout => clearTimeout(timeout));
  }

  getPowerName(powerOrId: any): string {
    // If the power object includes a resolved `power` with a name, prefer that
    const resolvedName = powerOrId?.power?.name || powerOrId?.power?.Name || powerOrId?.power?.Name;
    if (resolvedName) return String(resolvedName).toUpperCase();

    const powerId = typeof powerOrId === 'number' ? powerOrId : (powerOrId?.powerId ?? powerOrId?.id);
    switch (powerId) {
      case 1: return 'FIRST STRIKE';
      case 2: return 'THORNS';
      case 3: return 'HEAL';
      case 4: return 'BACKSTAB';
      case 5: return 'CHAOS';
      case 6: return 'POISON';
      case 7: return 'STUNNED';
      case 8: return 'EARTHQUAKE';
      case 9: return 'RANDOM PAIN';
      case 10: return 'RAGE';
      default: return 'UNKNOWN POWER';
    }
  }

  getPowerIcon(power: any): string {
    const p = power?.power ?? power;
    const normalizedName = String(p?.name ?? '').trim().toUpperCase();
    if (p?.iconUrl) return p.iconUrl;
    if (p?.iconURL) return p.iconURL;
    if (p?.IconURL) return p.IconURL;
    if (power?.iconUrl) return power.iconUrl;
    if (power?.iconURL) return power.iconURL;
    if (power?.IconURL) return power.IconURL;

    switch (normalizedName) {
      case 'FIRST STRIKE':
        return 'https://api.iconify.design/game-icons/bloody-sword.svg?color=white';
      case 'THORNS':
        return 'https://api.iconify.design/game-icons/spiked-shell.svg?color=white';
      case 'HEAL':
        return 'https://api.iconify.design/game-icons/health-normal.svg?color=white';
      case 'BACKSTAB':
        return 'https://api.iconify.design/game-icons/smoke-bomb.svg?color=white';
      case 'CHAOS':
        return 'https://api.iconify.design/game-icons/shuffle.svg?color=white';
      case 'POISON':
        return 'https://api.iconify.design/mdi/poison.svg?color=white';
      case 'STUNNED':
        return 'https://api.iconify.design/mdi/dizzy.svg?color=white';
      case 'EARTHQUAKE':
        return 'https://api.iconify.design/mdi/earthquake.svg?color=white';
      case 'RANDOM PAIN':
        return 'https://api.iconify.design/mdi/dice-6.svg?color=white';
      case 'RAGE':
        return 'https://api.iconify.design/mdi/fire.svg?color=white';
    }

    switch (power.powerId) {
      case 1: return 'https://api.iconify.design/game-icons/bloody-sword.svg?color=white'; // Épée sanglante / First strike
      case 2: return 'https://api.iconify.design/game-icons/spiked-shell.svg?color=white'; // Carapace piques / Thorns
      case 3: return 'https://api.iconify.design/game-icons/health-normal.svg?color=white';   // Croix / Heal
      case 4: return 'https://api.iconify.design/game-icons/smoke-bomb.svg?color=white';   // Nuage de fumée / Backstab
      case 5: return 'https://api.iconify.design/game-icons/shuffle.svg?color=white'; // Chaos
      case 6: return 'https://api.iconify.design/mdi/poison.svg?color=white'; // Poison
      case 7: return 'https://api.iconify.design/mdi/dizzy.svg?color=white'; // Stunned
      case 8: return 'https://api.iconify.design/mdi/earthquake.svg?color=white'; // Earthquake
      case 9: return 'https://api.iconify.design/mdi/dice-6.svg?color=white'; // RandomPain
      case 10: return 'https://api.iconify.design/mdi/fire.svg?color=white'; // Rage (guess)
      default: return 'https://api.iconify.design/game-icons/star-medal.svg?color=white'; // Par défaut
    }
  }

  isAnimatingPower(index: number): boolean {
    return this.showAnimation && index === this.currentAnimatingPowerIndex;
  }

  triggerPowerAnimation() {
    if (!this.powers || this.powers.length === 0) return;
    
    // Clear any previous timeouts
    this.animationTimeouts.forEach(timeout => clearTimeout(timeout));
    this.animationTimeouts = [];
    
    this.showAnimation = true;
    this.currentAnimatingPowerIndex = 0;
    this.animateNextPower();
  }

  private animateNextPower() {
    if (this.currentAnimatingPowerIndex >= (this.powers?.length || 0)) {
      this.showAnimation = false;
      return;
    }

    const timeout = setTimeout(() => {
      this.currentAnimatingPowerIndex++;
      this.animateNextPower();
    }, 2000); // 2 seconds per power

    this.animationTimeouts.push(timeout);
  }
}
