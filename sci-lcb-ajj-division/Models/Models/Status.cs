using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Models.Models
{
    public class Status
    {
        public const int POISON_STATUS_ID = 1;
        public const int POISONED_STATUS_ID = POISON_STATUS_ID;
        public const int STUNNED_STATUS_ID = 2;
        public const int RAGE_STATUS_ID = 3;

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IconURL { get; set; }

        [ValidateNever]
        [JsonIgnore]
        public virtual List<PlayableCardStatus> PlayableCardStatuses { get; set; }
    }
}
