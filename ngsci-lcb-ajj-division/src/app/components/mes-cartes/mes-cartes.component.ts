import { CommonModule, NgFor } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterOutlet } from '@angular/router';
import { Card } from 'src/app/models/models';
import { ApiService } from 'src/app/services/api.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-mes-cartes',
  standalone: true,
  imports: [FormsModule, CommonModule, NgFor, RouterOutlet],
  templateUrl: './mes-cartes.component.html',
  styleUrl: './mes-cartes.component.css'
})
export class MesCartesComponent {
cards: Card[] = [];

  constructor(public router: Router, public apiService: ApiService) { }

  ngOnInit() {
  }

}
