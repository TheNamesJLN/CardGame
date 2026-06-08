using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Models.Interfaces;

namespace Models.Models
{
    public class StartingCard : IModel
    {
        public StartingCard() { }

        public int Id { get; set; }

        public int CardId { get; set; }
        [ValidateNever]
        public virtual Card Card { get; set; }
    }
}
