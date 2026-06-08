using System.Text.Json.Serialization;
using Models.Interfaces;

namespace Models.Models
{
	public class PlayableCard : IModel
    {
		public PlayableCard()
		{
            Statuses = [];
		}

        public PlayableCard(Card c)
        {
			Card = c;
            Health = c.Health;
            Attack = c.Attack;
            Statuses = [];
        }

        public int Id { get; set; }
		public virtual Card Card { get; set; }
		public int Health { get; set; }
        public int Attack { get; set; }

        public virtual List<PlayableCardStatus> Statuses { get; set; }

        // Index du battlefield
        public int Index { get; set; }

        // Si la carte à jouer est dans la pioche du joueur
        public int? CardsPileOwnerId { get; set; }
        [JsonIgnore]
        public virtual MatchPlayerData? CardsPileOwner { get; set; }

        // Si la carte à jouer est dans la main du joueur
        public int? HandOwnerId { get; set; }
        [JsonIgnore]
        public virtual MatchPlayerData? HandOwner { get; set; }

        // Si la carte à jouer est sur le champ de battaille du joueur
        public int? BattleFieldOwnerId { get; set; }
        [JsonIgnore]
        public virtual MatchPlayerData? BattleFieldOwner { get; set; }

        // Si la carte à jouer est au cimetière du joueur (elle a été tuée)
        public int? GraveyardOwnerId { get; set; }
	    [JsonIgnore]
        public virtual MatchPlayerData? GraveyardOwner { get; set; }

        public bool HasPower(int powerId)
        {
            return Card?.CardPowers?.Any(cp => cp.PowerId == powerId || cp.Power?.Id == powerId) == true;
        }

        public int GetPowerValue(int powerId)
        {
            CardPower? cardPower = Card?.CardPowers?.FirstOrDefault(cp => cp.PowerId == powerId || cp.Power?.Id == powerId);
            return cardPower?.Value ?? 0;
        }

        public bool HasStatus(int statusId)
        {
            return Statuses?.Any(s => s.StatusId == statusId || s.Status?.Id == statusId) == true;
        }

        public void AddStatusValue(int statusId, int value)
        {
            if (value == 0)
            {
                return;
            }

            Statuses ??= [];

            PlayableCardStatus? status = Statuses.FirstOrDefault(s => s.StatusId == statusId || s.Status?.Id == statusId);

            if (status == null)
            {
                if (value > 0)
                {
                    Statuses.Add(new PlayableCardStatus
                    {
                        StatusId = statusId,
                        Value = value,
                        PlayableCard = this
                    });
                }

                return;
            }

            status.Value += value;

            if (status.Value <= 0)
            {
                Statuses.Remove(status);
            }
        }

        public int GetStatusValue(int statusId)
        {
            PlayableCardStatus? status = Statuses?.FirstOrDefault(s => s.StatusId == statusId || s.Status?.Id == statusId);
            return status?.Value ?? 0;
        }
    }
}
