using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Models.Interfaces;

namespace Models.Models
{
    public class Deck : IModel
    {
        public Deck() { }
        public int Id { get; set; }
        public string Name { get; set; }
        public int PlayerID { get; set; }
        [ValidateNever]
        public virtual Player Player { get; set; }
        public bool IsCurrent { get; set; }
        public virtual List<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}
