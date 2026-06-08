import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-waiting-dialog',
  standalone: true,
  imports: [CommonModule, MatProgressSpinnerModule],
  template: 
  `<div class="wrapper">
      <img class="spinner" src="assets/Victory.png" alt="Victoire!!!">
      <p class="text">Victoire!!!</p>
    </div>`,

  styles: [
    `:host { display: block; }
    .wrapper {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      width: wrap-content;
      height: wrap-content;
      box-sizing: border-box;
      padding: 16px;
    }
    .spinner {
      display: block;
      margin-bottom: 12px;
      width: 200px;
      height: 200px;
      object-fit: contain;
    }
    .text { margin: 0; text-align: center; }`
  ]
})
export class VictoryDialogComponent {}
