using Models.Models;

namespace WebApi.Combat
{
    public class HealEvent : MatchEvent
    {
        public override string EventType => "Heal";
        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }
        public int Value { get; set; }

        public HealEvent(MatchPlayerData currentPlayerData, int playableCardId, int healValue)
        {
            PlayerId = currentPlayerData.PlayerId;
            PlayableCardId = playableCardId;
            Value = healValue;

            Events = [];
            // Lorsque la carte courante a l'événement Heal, elle soigne toutes les cartes alliées de healValue incluant elle-même avant d'attaquer
            for (int i = currentPlayerData.BattleField.Count - 1; i >= 0; i--)
            {
                Events.Add(new CardHealEvent(PlayerId, currentPlayerData.GetOrderedBattleField().ElementAt(i), healValue));
            }
        }
    }
}
