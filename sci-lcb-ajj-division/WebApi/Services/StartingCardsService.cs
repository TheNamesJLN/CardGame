using Models.Data;
using Models.Models;

namespace WebApi.Services
{
	public class StartingCardsService
    {
        private ApplicationDbContext _dbContext;

        public StartingCardsService(ApplicationDbContext context)
        {
            _dbContext = context;
        }

        public List<Card> GetStartingCards() {
            // Stub: Pour l'intant, le stub retourne simplement les 7 premières cartes
            // L'implémentation réelle devra retourner les cartes référées par les starting cards configuré par l'administarteur
            // L'implémentation est la responsabilité de la personne en charge de la partie [Administration MVC]
            
            // Permet de récupérer l'ensemble des cartes référées par les starting cards configuré par l'administrateur.
            return _dbContext.StartingCards.Select(sc =>sc.Card).ToList();
        }
    }
}

