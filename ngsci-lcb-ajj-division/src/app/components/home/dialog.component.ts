import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-waiting-dialog',
  standalone: true,
  imports: [CommonModule, MatProgressSpinnerModule],
  template: 
  `<div class="wrapper">
      <img class="spinner" src="assets/Waiting.gif" alt="Loading...">
      <p class="text">Recherche d'un adversaire...</p>
    </div>`,

  styles: [
    `:host { display: block; }
    .wrapper {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      width: 280px;
      height: 160px;
      box-sizing: border-box;
      padding: 16px;
    }
    .spinner {
      display: block;
      margin-bottom: 12px;
      width: 80px;
      height: 80px;
      object-fit: contain;
    }
    .text { margin: 0; text-align: center; }`
  ]
})
export class DialogComponent {}
