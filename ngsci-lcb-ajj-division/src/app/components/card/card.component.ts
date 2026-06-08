import { Component, Input, OnInit } from '@angular/core';
import { Card, PlayableCardStatus } from 'src/app/models/models';
import { MatCardModule } from '@angular/material/card';
import { CardPowersDisplayComponent } from '../card-powers-display/card-powers-display.component';


@Component({
    selector: 'app-card',
    templateUrl: './card.component.html',
    styleUrls: ['./card.component.css'],
    standalone: true,
    imports: [MatCardModule, CardPowersDisplayComponent]
})
export class CardComponent implements OnInit {

  @Input() card?:Card;
  // statuses passed from PlayableCard.statuses
  @Input() statuses?: PlayableCardStatus[];
  @Input() show:string = "front";
  @Input() health:number = 0;
  beautifulBackUrl = "https://limbuscompany.wiki.gg/images/DanteArt.png";

  constructor() { }

  ngOnInit() {

  }

}
