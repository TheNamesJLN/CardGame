using Models.Models;

namespace WebApi.Combat
{
    public class PoisonEvent : MatchEvent
    {
        public override string EventType => "Poison";

        public bool Applied { get; }

        public PoisonEvent(MatchPlayerData currentPlayerData, PlayableCard current)
        {
            Events = [];

            Applied = current.HasStatus(Status.POISON_STATUS_ID);

            if (Applied)
            {
                Events.Add(new CardDamageEvent(currentPlayerData, current, current.GetStatusValue(Status.POISON_STATUS_ID)));
            }
        }

        public static void ApplyStatus(PlayableCard target, int value)
        {
            target.AddStatusValue(Status.POISON_STATUS_ID, value);
        }
    }
}
