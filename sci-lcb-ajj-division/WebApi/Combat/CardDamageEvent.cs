using Models.Models;

namespace WebApi.Combat
{
    public class CardDamageEvent : MatchEvent
    {
        public override string EventType => "CardDamage";
        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }
        public int Damage { get; set; }

        public CardDamageEvent(MatchPlayerData currentPlayerData, PlayableCard current, int damage)
        {
            PlayerId = currentPlayerData.PlayerId;
            PlayableCardId = current.Id;
            Damage = damage;

            Events = [];

            current.Health -= damage;
            RageEvent.ApplyOnDamage(current);

            if (current.Health <= 0) 
            {
                Events.Add(new CardDeathEvent(currentPlayerData, current));
            }
        }
    }
}
