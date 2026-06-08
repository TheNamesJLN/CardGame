using Models.Models;

namespace WebApi.Combat
{
    public class AttackEvent : MatchEvent
    {
        public override string EventType => "Attack";

        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }

        public AttackEvent(Match match, MatchPlayerData currentPlayerData, MatchPlayerData opposingPlayerData, PlayableCard current, PlayableCard? opposing)
        {
            PlayerId = currentPlayerData.PlayerId;
            PlayableCardId = current.Id;

            Events = [];

            int currentAttackDamage = current.Attack + RageEvent.GetAttackBonus(current);
            int opposingAttackDamage = opposing?.Attack ?? 0;
            if (opposing != null)
            {
                opposingAttackDamage += RageEvent.GetAttackBonus(opposing);
            }

            if (opposing != null)
            {
                int opposingCardFullHealth = opposing.Card.Health;

                if (current.HasPower(Power.BACKSTAB_ID) && opposing.Health == opposingCardFullHealth)
                {
                    Events.Add(new BackstabEvent(opposingPlayerData, opposing, currentAttackDamage, current.GetPowerValue(Power.BACKSTAB_ID)));
                } else
                {
                    Events.Add(new CardDamageEvent(opposingPlayerData, opposing, currentAttackDamage));
                }

                if (current.HasPower(Power.POISON_ID))
                {
                    PoisonEvent.ApplyStatus(opposing, current.GetPowerValue(Power.POISON_ID));
                }

                if (current.HasPower(Power.STUNNED_ID))
                {
                    StunnedEvent.ApplyStatus(opposing, current.GetPowerValue(Power.STUNNED_ID));
                }

                if (current.HasPower(Power.FIRST_STRIKE_ID) && opposing.Health <= currentAttackDamage)
                {
                    Events.Add(new FirstStrikeEvent(currentPlayerData.PlayerId, current.Id));
                }
                else
                {
                    Events.Add(new CardDamageEvent(currentPlayerData, current, opposingAttackDamage));
                }
            }
            else 
            {
                Events.Add(new PlayerDamageEvent(match, opposingPlayerData, currentPlayerData, currentAttackDamage));
            }
        }
    }
}
