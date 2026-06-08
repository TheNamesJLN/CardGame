using Models.Models;

namespace WebApi.Combat
{
    public class CardDeathEvent : MatchEvent
    {
        public override string EventType => "CardDeath";

        public int PlayerId { get; set; }
        public int PlayableCardId { get; set; }

        public CardDeathEvent(MatchPlayerData currentPlayerData, PlayableCard dyingCard)
        {
            PlayerId = currentPlayerData.PlayerId;
            PlayableCardId = dyingCard.Id;

            Events = [];

            // Dans le cas de la mort d'une carte d'un joueur, on retire la carte du battlefield de ce dernier et on l'ajoute au Graveyard
            currentPlayerData.RemoveCardFromBattleField(dyingCard);
            currentPlayerData.Graveyard.Add(dyingCard);


        }
    }
}
