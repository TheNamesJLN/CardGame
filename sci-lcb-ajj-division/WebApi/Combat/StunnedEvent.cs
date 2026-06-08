using Models.Models;

namespace WebApi.Combat
{
    public class StunnedEvent : MatchEvent
    {
        public override string EventType => "Stunned";

        public bool Applied { get; }

        public StunnedEvent(PlayableCard current)
        {
            Events = [];

            Applied = current.HasStatus(Status.STUNNED_STATUS_ID);

            if (Applied)
            {
                current.AddStatusValue(Status.STUNNED_STATUS_ID, -1);
            }
        }

        public static void ApplyStatus(PlayableCard target, int value)
        {
            target.AddStatusValue(Status.STUNNED_STATUS_ID, value);
        }
    }
}
