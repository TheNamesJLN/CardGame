using Models.Models;

namespace WebApi.Combat
{
    public class PlayerDeathEvent : MatchEvent
    {
        public override string EventType => "PlayerDeath";
        public int WinningPlayerId { get; set; }
        public int LosingPlayerId { get; set; }

        public PlayerDeathEvent(Match match, MatchPlayerData winningPlayerData, MatchPlayerData losingPlayerData) 
        {
            WinningPlayerId = winningPlayerData.PlayerId;
            LosingPlayerId = losingPlayerData.PlayerId;

            Events = [];

            Events.Add(new EndMatchEvent(match, winningPlayerData, losingPlayerData));
        }
    }
}
