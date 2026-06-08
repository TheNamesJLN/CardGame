using Models.Models;

namespace WebApi.Combat
{
    public class RageEvent : MatchEvent
    {
        public override string EventType => "Rage";

        public RageEvent()
        {
            Events = [];
        }

        public static int GetAttackBonus(PlayableCard current)
        {
            return current.GetStatusValue(Status.RAGE_STATUS_ID);
        }

        public static void ApplyOnDamage(PlayableCard current)
        {
            if (current.Health > 0 && current.HasPower(Power.RAGE_ID))
            {
                current.AddStatusValue(Status.RAGE_STATUS_ID, current.GetPowerValue(Power.RAGE_ID));
            }
        }
    }
}
