using Models.Models;

namespace WebApi.Combat
{
    public class ThornsEvent : MatchEvent
    {
        public override string EventType => "Thorns";

        public int PlayerId { get; set; }

        public int PlayableCardId { get; set; }

        public int Value { get; set; }

        public ThornsEvent(int defendingPlayerId,  int defendingPlayableCardId, int thornsDamageValue,
            MatchPlayerData attackingPlayerData, PlayableCard attackingPlayableCard)
        {
            PlayerId = defendingPlayerId;
            PlayableCardId = defendingPlayableCardId;
            Value = thornsDamageValue;

            Events = [];

            Events.Add(new CardDamageEvent(attackingPlayerData, attackingPlayableCard, thornsDamageValue));
        }
    }
}
