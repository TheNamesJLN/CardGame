using Models.Models;

namespace WebApi.Combat
{
    public class BackstabEvent : MatchEvent
    {
        public override string EventType => "Backstab";

        public int PlayerId { get; set; }

        public int PlayableCardId { get; set; }

        public int Value { get; set; }

        public BackstabEvent(MatchPlayerData attackedPlayerData, PlayableCard attackedCard, int attackingCardDamage, int backstabValue)
        {
            PlayerId = attackedPlayerData.PlayerId;
            PlayableCardId = attackedCard.Id;
            Value = backstabValue;

            Events = [];

            Events.Add(new CardDamageEvent(attackedPlayerData, attackedCard, attackingCardDamage + backstabValue));
        }
    }
}
