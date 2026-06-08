using Models.Models;
using WebApi.Services;

namespace WebApi.Combat
{
    public class PlayerStartTurnEvent : MatchEvent
    {
        public override string EventType => "PlayerStartTurn";

        public int PlayerId { get; set; }
        // L'évènement lorsqu'un joueur débutte son tour
        public PlayerStartTurnEvent(MatchPlayerData playerData, int nbManaPerTurn)
        {
            PlayerId = playerData.PlayerId;
            Events = [];

            // Piger 1 carte
            Events.Add(new DrawCardEvent(playerData));
            // Gagner du mana (nbManaPerTurn)
            Events.Add(new GainManaEvent(playerData, nbManaPerTurn));
        }

    }
}
