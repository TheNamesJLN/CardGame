import { CommonModule, NgFor } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterOutlet } from '@angular/router';
import { Card } from 'src/app/models/models';
import { ApiService } from 'src/app/services/api.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-magasin',
  standalone: true,
  imports: [FormsModule, CommonModule, NgFor, RouterOutlet],
  templateUrl: './magasin.component.html',
  styleUrls: ['./magasin.component.css']
})
export class MagasinComponent implements OnInit {

  cards: Card[] = [];

  constructor(public router: Router, public apiService: ApiService) { }

  ngOnInit() {
    
  }

  
}
