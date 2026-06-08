using Models.Models;

namespace WebApi.Combat
{
    public class PlayerDamageEvent : MatchEvent
    {
        public override string EventType => "PlayerDamage";

        public int PlayerId { get; set; }
        public int Damage { get; set; }

        public PlayerDamageEvent(Match match, MatchPlayerData defendingPlayerData, MatchPlayerData attackingPlayerData, int damageReceived)
        {
            PlayerId = defendingPlayerData.PlayerId;
            Damage = damageReceived;
            
            Events = [];

            defendingPlayerData.Health -= damageReceived;
            if(defendingPlayerData.Health <= 0)
            {
                Events.Add(new PlayerDeathEvent(match, attackingPlayerData, defendingPlayerData));
            }
        }
    }
}
