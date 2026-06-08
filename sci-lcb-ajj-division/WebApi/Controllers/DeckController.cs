using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models.Models;
using WebApi.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DeckController : ControllerBase
    {
        private DeckService _deckService;
        private UserManager<IdentityUser> _userManager;
        public DeckController(DeckService deckService, UserManager<IdentityUser> userManager)
        {
            _deckService = deckService;
            _userManager = userManager;
        }

        [HttpGet]
        [Authorize]
        public ActionResult<IEnumerable<Deck>> GetPlayerDecks()
        {
            //IdentityUser? user = await _userManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            //if (user == null)
            //{
               // return Unauthorized();
            //}
            //string currentUserId = user.Id;
            //return Ok(_deckService.GetPlayerDecks(currentUserId));

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            try
            {
                var decks = _deckService.GetPlayerDecks(userId);
                return Ok(decks);
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        public class CreateDeckDto
        {
            public string Name { get; set; } = string.Empty;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateDeck([FromBody] CreateDeckDto dto)
        {
            IdentityUser? user = await _userManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (user == null)
            {
                return Unauthorized();
            }
            string currentUserId = user.Id;
            return Ok(_deckService.CreateDeck(dto.Name, currentUserId));
        }

        [HttpDelete("/api/Deck/{id}")]
        [Authorize]
        public IActionResult DeleteDeck(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            try
            {
                bool deleted = _deckService.DeleteDeck(id, userId);
                return Ok(deleted);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpPost("{id}")]
        [Authorize]
        public IActionResult SetCurrentDeck(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                bool ok = _deckService.MakeCurrentDeck(id, userId);
                if (!ok)
                    return BadRequest(new { Error = "Impossible de rendre ce deck courant (introuvable ou non autorisé)." });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpGet("{deckId}")]
        [Authorize]
        public IActionResult GetAvailableCards(int deckId)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var cards = _deckService.GetAddableCards(userId, deckId);
                return Ok(cards);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        public class AddCardDto
        {
            public int DeckId { get; set; }
            public int OwnedCardId { get; set; }
        }

        [HttpPost]
        [Authorize]
        public IActionResult AddCardToDeck([FromBody] AddCardDto dto)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            if (dto == null)
                return BadRequest(new { Error = "Body manquant." });

            try
            {
                bool added = _deckService.AddCardToDeck(dto.DeckId, dto.OwnedCardId, userId);
                return Ok(added);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        public class RemoveCardDto
        {
            public int DeckId { get; set; }
            public int OwnedCardId { get; set; }
        }

        [HttpDelete]
        [Authorize]
        public IActionResult RemoveCardFromDeck([FromBody] RemoveCardDto dto)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                bool removed = _deckService.RemoveCardFromDeck(dto.DeckId, dto.OwnedCardId, userId);
                if (!removed)
                    return BadRequest(new { Error = "Suppression refusée (introuvable ou non autorisé)." });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

    }
}
