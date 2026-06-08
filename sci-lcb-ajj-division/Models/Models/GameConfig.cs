using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.Interfaces;

namespace Models.Models
{
    public class GameConfig: IModel
    {
        public GameConfig() { }
        
        public int Id { get; set; }
        [DisplayName("Nb. cartes à piger")]
        public int NbCardsToDraw { get; set; }
        [DisplayName("Mana par tour")]
        public int ManaByTurn { get; set; }
        [DisplayName("Nb. decks")]
        public int NbDecksMax { get; set; } = 3;
        [DisplayName("Nb. cartes par deck")]
        public int NbCardsMaxByDeck { get; set; } = 12;

    }
}
