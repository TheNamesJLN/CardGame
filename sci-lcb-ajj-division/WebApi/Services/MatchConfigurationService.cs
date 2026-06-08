using Models.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApi.Services
{
	public class MatchConfigurationService
    {
        private ApplicationDbContext _dbContext;

        public MatchConfigurationService(ApplicationDbContext context)
        {
            _dbContext = context;
        }

        public int GetNbCardsToDraw() {
            // Permet de récupérer la première configuration dans la base de données.
            // Dans ce cas-ci, c'est la configuration définie dans le seed
            // avec une quantité de 4 cartes à piger et 3 manas par tour.
            var gameConfig = _dbContext.GameConfigs.First();

            // Stub: Pour l'intant, le stub retourne simplement 3
            // L'implémentation réelle devra la valeur configurée
            // L'implémentation est la responsabilité de la personne en charge de la partie [Administration MVC]

            // Retourne le nombre de cartes reçu au début de la partie
            return gameConfig.NbCardsToDraw;
        }

        public int GetNbManaPerTurn()
        {
            // Permet de récupérer la première configuration dans la base de données.
            // Dans ce cas-ci, c'est la configuration définie dans le seed
            // avec une quantité de 4 cartes à piger et 3 manas par tour.
            var gameConfig = _dbContext.GameConfigs.First();

            // Stub: Pour l'intant, le stub retourne simplement 2
            // L'implémentation réelle devra la valeur configurée
            // L'implémentation est la responsabilité de la personne en charge de la partie [Administration MVC]

            //Retourne le nombre de mana reçu par tour.
            return gameConfig.ManaByTurn;
        }
    }
}

