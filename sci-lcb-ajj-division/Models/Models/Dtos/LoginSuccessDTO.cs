using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Models.Dtos
{
    public class LoginSuccessDTO
    {
        [Required]
        public string Token { get; set; } = "";

        [Required]
        public int PlayerId { get; set; }

        [Required]
        public string PlayerName { get; set; } = "";
    }
}
