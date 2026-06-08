using Models.Models;

namespace WebApi.Combat
{
    public class CombatEvent : MatchEvent
    {
        public override string EventType => "Combat";

        public CombatEvent(Match match, MatchPlayerData currentPlayerData, MatchPlayerData opposingPlayerData) 
        {
            Events = [];

            if (ChaosEvent.ShouldApply(currentPlayerData, opposingPlayerData))
            {
                Events.Add(new ChaosEvent(currentPlayerData, opposingPlayerData));
            }

            var currentBattleField = currentPlayerData.GetOrderedBattleField().ToList();
            var opposingBattleField = opposingPlayerData.GetOrderedBattleField().ToList();

            for (int i = currentBattleField.Count - 1; i >= 0; i--)
            {
                var currentCard = currentBattleField[i];
                PlayableCard? opposingCard = i < opposingBattleField.Count ? opposingBattleField[i] : null;

                Events.Add(new CardActivationEvent(match, currentPlayerData, opposingPlayerData, currentCard, opposingCard));
            }
        }
    }
}
