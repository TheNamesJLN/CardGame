using Models.Models;
using WebApi.Services;

namespace WebApi.Combat
{
    public class PlayCardEvent : MatchEvent
    {
        public override string EventType => "PlayCard";

        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }
        public int ManaCost { get; set; }
        // TODO: Ajouter tout ce qui manque
        public PlayCardEvent(MatchPlayerData currentPlayerData, PlayableCard playedCard, IRandomNumberGenerator? randomService = null)
        {
            PlayerId = currentPlayerData.PlayerId;
            PlayableCardId = playedCard.Id;
            ManaCost = playedCard.Card.Cost;

            Events = [];

            currentPlayerData.Mana -= ManaCost;
            currentPlayerData.Hand.Remove(playedCard);

            if (playedCard.Card.IsSpell)
            {
                MatchPlayerData opposingPlayerData = currentPlayerData.OpposingPlayerData ?? throw new Exception("Impossible de trouver le joueur adverse");

                if (playedCard.HasPower(Power.EARTHQUAKE_ID))
                {
                    Events.Add(new EarthquakeEvent(currentPlayerData, opposingPlayerData, playedCard, playedCard.GetPowerValue(Power.EARTHQUAKE_ID)));
                }
                else if (playedCard.HasPower(Power.RANDOM_PAIN_ID))
                {
                    Events.Add(new RandomPainEvent(currentPlayerData, opposingPlayerData, playedCard, randomService));
                }

                currentPlayerData.Graveyard.Add(playedCard);
                return;
            }

            currentPlayerData.AddCardToBattleField(playedCard);
        }
    }
}
