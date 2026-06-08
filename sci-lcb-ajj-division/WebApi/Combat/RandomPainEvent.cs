using Models.Models;
using WebApi.Services;

namespace WebApi.Combat
{
    public class RandomPainEvent : MatchEvent
    {
        public override string EventType => "RandomPain";

        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }
        public int Damage { get; set; }
        public int TargetCardId { get; set; }

        public RandomPainEvent(MatchPlayerData currentPlayerData, MatchPlayerData opposingPlayerData, PlayableCard playedCard, IRandomNumberGenerator? randomService = null)
        {
            PlayerId = currentPlayerData.PlayerId;
            PlayableCardId = playedCard.Id;

            Events = [];

            if (opposingPlayerData.BattleField.Count == 0)
            {
                return;
            }

            randomService ??= new RandomNumberGenerator();

            int targetIndex = randomService.Next(0, opposingPlayerData.BattleField.Count);
            PlayableCard target = opposingPlayerData.GetOrderedBattleField().ElementAt(targetIndex);

            TargetCardId = target.Id;
            Damage = randomService.Next(1, 7);

            Events.Add(new CardDamageEvent(opposingPlayerData, target, Damage));
        }
    }
}
