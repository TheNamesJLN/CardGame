using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.Models;

namespace WebApi.Services
{
	public class PlayersService
    {
        private ApplicationDbContext _dbContext;
        private StartingCardsService _startingCardsService;

        public PlayersService(ApplicationDbContext context, StartingCardsService startingCardsService)
        {
            _dbContext = context;
            _startingCardsService = startingCardsService;
        }

        public Player CreatePlayer(IdentityUser user)
        {
            Player p = new Player()
            {
                Id = 0,
                UserId = user.Id,
                Name = user.Email!
            };

            // TODO: Utilisez le service StartingCardsService pour obtenir les cartes de départ
            var cartesDepart = _startingCardsService.GetStartingCards();
            // TODO: Ajoutez ces cartes au joueur en utilisant le modèle OwnedCard que vous allez devoir ajouter
            p.OwnedCards = new();
            foreach(var carte in cartesDepart)
            {
                OwnedCard ownedCard = new OwnedCard()
                {
                    Id = 0,
                    CardId = carte.Id,
                    PlayerId = p.Id
                };
                p.OwnedCards.Add(ownedCard);
            }
            _dbContext.Add(p);
            _dbContext.SaveChanges();

            return p;
        }

        public virtual Player GetPlayerFromUserId(string userId)
        {
            return _dbContext.Players
                .Include(p => p.OwnedCards!)
                    .ThenInclude(oc => oc.Card)
                        .ThenInclude(c => c.CardPowers)
                .Single(p => p.UserId == userId);
        }

        public Player GetPlayerFromUserName(string userName)
        {
            return _dbContext.Players
                .Include(p => p.OwnedCards!)
                    .ThenInclude(oc => oc.Card)
                        .ThenInclude(c => c.CardPowers)
                .Single(p => p.User!.UserName == userName);
        }
    }
}

