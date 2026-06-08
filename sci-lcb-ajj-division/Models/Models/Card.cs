using System.ComponentModel;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Models.Interfaces;

namespace Models.Models
{
    public class Card:IModel
	{
		public Card() { }

		public int Id { get; set; }
		[DisplayName("Nom")]
		public string Name { get; set; } = "";
        [DisplayName("Attaque")]
        public int Attack { get; set; }
        [DisplayName("Points de vie")]
        public int Health { get; set; }
        [DisplayName("Coût en mana")]
        public int Cost { get; set; }
        [DisplayName("Url de l'image")]
        public string ImageUrl { get; set; } = "";

        [DisplayName("Spell")]
        public bool IsSpell { get; set; }

        [JsonIgnore]
		[ValidateNever]
		public virtual List<StartingCard>? StartingCards { get; set; }

        [ValidateNever]
        public virtual List<CardPower> CardPowers { get; set; }
    }
}

