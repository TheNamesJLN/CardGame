import { Component, Input, OnInit } from '@angular/core';
import { PlayableCard } from 'src/app/models/models';
import { CardComponent } from '../../components/card/card.component';
import { HubService } from '../../services/hub.service';


@Component({
    selector: 'app-playerhand',
    templateUrl: './playerhand.component.html',
    styleUrls: ['./playerhand.component.css'],
    standalone: true,
    imports: [CardComponent]
})
export class PlayerhandComponent implements OnInit {

  @Input() cards: PlayableCard[] = [];

  constructor(private hubService: HubService) { }

  ngOnInit() {
  }

  async click(playableCardId:any){
    // Invoquer la méthode PlayCard sur le serveur avec l'id de la carte
    await this.hubService.playCard(playableCardId);
  }
}
