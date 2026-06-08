using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Models.Interfaces;

namespace Models.Models
{
    public class DeckCard : IModel
    {
        public DeckCard() { }
        public int Id { get; set; }
        public int OwnedCardId { get; set; }
        [ValidateNever]
        public virtual OwnedCard OwnedCard { get; set; }
        public int DeckId { get; set; }
        [ValidateNever]
        public virtual Deck Deck { get; set; }
    }
}
