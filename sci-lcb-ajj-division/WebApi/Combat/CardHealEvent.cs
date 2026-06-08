using Models.Models;

namespace WebApi.Combat
{
    public class CardHealEvent : MatchEvent
    {
        public override string EventType => "CardHeal";
        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }
        public int Value { get; set; }

        public CardHealEvent(int playerId, PlayableCard current, int maxHealValue)
        {
            PlayerId = playerId;
            PlayableCardId = current.Id;
            
            // Regarde le health maximal que la carte courante jouée peut avoir
            int maxHealth = current.Card.Health;

            // Regarde en théorie quel est le health de la carte courante après le heal
            int neededHealValue = maxHealth - current.Health;

            Value = maxHealValue <= neededHealValue ? maxHealValue : neededHealValue;

            Events = [];

            // Si le health de la carte après l'événement CardHeal est en théorie supérieur ou égal au health de départ de la carte,
            // son health courant devient celui du départ. Sinon, il devient le health théorique après le heal.
            current.Health += Value;
        }
    }
}
