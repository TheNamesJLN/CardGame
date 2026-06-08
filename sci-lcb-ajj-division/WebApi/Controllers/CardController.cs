using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Models.Data;
using Models.Models;
using WebApi.Services;

namespace WebApi.Controllers
{

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CardController : ControllerBase
    {
        private CardsService _cardsService;
        private UserManager<IdentityUser> _userManager;
        public CardController(CardsService cardsService, UserManager<IdentityUser> userManager)
        {
            _cardsService = cardsService;
            _userManager = userManager;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Card>> GetAllCards()
        {
            return Ok(_cardsService.GetAllCards());
        }

        // TODO: La version réelle devra utiliser [Authorize] pour protéger les données est s'assurer d'avoir accès au User
        // Et l'utiliser pour obtenir l'Id de l'utilisateur
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<Card>>> GetPlayersCards()
        {
            // Trouver l'utilisateur via son token
            IdentityUser? user = await _userManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (user == null)
            {
                return Unauthorized();
            }
            string currentUserId = user.Id;
            return Ok(_cardsService.GetPlayersCards(currentUserId));
        }
    }
}
