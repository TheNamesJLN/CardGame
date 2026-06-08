using Models.Models;

namespace WebApi.Combat
{
    public class CardActivationEvent : MatchEvent
    {
        public override string EventType => "CardActivation";

        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }

        public CardActivationEvent(Match match, MatchPlayerData currentPlayerData, MatchPlayerData opposingPlayerData, PlayableCard current, PlayableCard? opposing)
        {
            PlayerId = currentPlayerData.PlayerId;
            PlayableCardId = current.Id;

            Events = [];

            PoisonEvent poisonEvent = new(currentPlayerData, current);
            if (poisonEvent.Applied)
            {
                Events.Add(poisonEvent);
            }

            if (current.Health <= 0 && current.Card.Health > 0)
            {
                return;
            }

            StunnedEvent stunnedEvent = new(current);
            if (stunnedEvent.Applied)
            {
                Events.Add(stunnedEvent);
                return;
            }

            if (current.HasPower(Power.HEAL_ID))
            {
                Events.Add(new HealEvent(currentPlayerData, current.Id, current.GetPowerValue(Power.HEAL_ID)));
            }

            if (opposing != null && opposing.HasPower(Power.THORNS_ID))
            {
                Events.Add(new ThornsEvent(opposingPlayerData.PlayerId, opposing.Id, opposing.GetPowerValue(Power.THORNS_ID), currentPlayerData, current));
            }

            if (current.Health != 0 || current.Card.Health == 0)
            {
                Events.Add(new AttackEvent(match, currentPlayerData, opposingPlayerData, current, opposing));
            }
        }
    }
}
