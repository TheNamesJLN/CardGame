using Models.Models;

namespace WebApi.Combat
{
    public class ChaosEvent : MatchEvent
    {
        public override string EventType => "Chaos";

        public static bool ShouldApply(MatchPlayerData currentPlayerData, MatchPlayerData opposingPlayerData)
        {
            return currentPlayerData.BattleField.Any(card => card.HasPower(Power.CHAOS_ID))
                || (currentPlayerData.BattleField.Count > 0
                    && opposingPlayerData.BattleField.Count > 0
                    && currentPlayerData.BattleField.All(card => card.Attack == 0)
                    && opposingPlayerData.BattleField.All(card => card.Attack == 0));
        }

        public ChaosEvent(MatchPlayerData currentPlayerData, MatchPlayerData opposingPlayerData)
        {
            Events = [];

            ApplyChaos(currentPlayerData);
            ApplyChaos(opposingPlayerData);
        }

        private static void ApplyChaos(MatchPlayerData playerData)
        {
            var cards = playerData.GetOrderedBattleField().ToList();

            foreach (var card in cards)
            {
                (card.Attack, card.Health) = (card.Health, card.Attack);
            }

            foreach (var card in cards)
            {
                if (card.Health <= 0 && playerData.BattleField.Contains(card))
                {
                    new CardDeathEvent(playerData, card);
                }
            }
        }
    }
}
