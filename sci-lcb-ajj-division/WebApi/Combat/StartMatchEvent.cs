using Models.Models;

namespace WebApi.Combat
{
    public class StartMatchEvent : MatchEvent
    {
        public override string EventType => "StartMatch";

        public StartMatchEvent(Match match, MatchPlayerData currentPlayerData, MatchPlayerData opposingPlayerData, int nbCardsToDraw, int nbManaPerTurn)
        {
            Events = [];

            //les joueurs piochent des cartes pour commencer le match (nbCardsToDraw)
            for (int i = 0; i < nbCardsToDraw; i++)
            {
                Events.Add(new DrawCardEvent(currentPlayerData));
                Events.Add(new DrawCardEvent(opposingPlayerData));
            }

            //les joueurs recoivenent du mana pour commencer le match (nbManaPerTurn)
            Events.Add(new PlayerStartTurnEvent(currentPlayerData, nbManaPerTurn));
        }
    }
}
