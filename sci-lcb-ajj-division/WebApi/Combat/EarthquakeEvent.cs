using Models.Models;

namespace WebApi.Combat
{
    public class EarthquakeEvent : MatchEvent
    {
        public override string EventType => "Earthquake";

        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }
        public int Damage { get; set; }

        public EarthquakeEvent(MatchPlayerData currentPlayerData, MatchPlayerData opposingPlayerData, PlayableCard playedCard, int damage)
        {
            PlayerId = currentPlayerData.PlayerId;
            PlayableCardId = playedCard.Id;
            Damage = damage;

            Events = [];

            DamageAllCards(currentPlayerData, damage);
            DamageAllCards(opposingPlayerData, damage);
        }

        private void DamageAllCards(MatchPlayerData playerData, int damage)
        {
            var cards = playerData.GetOrderedBattleField().ToList();

            foreach (var card in cards)
            {
                Events.Add(new CardDamageEvent(playerData, card, damage));
            }
        }
    }
}
