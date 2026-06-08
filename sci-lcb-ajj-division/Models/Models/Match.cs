using Models.Interfaces;

namespace Models.Models
{
	public class Match : IModel
    {
		public Match()
		{
		}

        // Pour créer un nouveau match pour 2 joueurs
        public Match(Player playerA, Player playerB)
        {
            Id = 0;
            IsMatchCompleted = false;
            UserAId = playerA.UserId;
            PlayerDataA = new MatchPlayerData(playerA);
            UserBId = playerB.UserId;
            PlayerDataB = new MatchPlayerData(playerB);
            LinkPlayers();
        }

        public int Id { get; set; }
        
        public bool IsPlayerATurn { get; set; } = false;

        public bool IsMatchCompleted { get; set; } = false;


        // Ici on garde simplement un copie des UserIds et non une véritable référence vers les IdentityUser
        // C'est simplement pour réduire la complexité du modèle de données EntitfyFramework
        // Lorsque les relations deviennent plus complexes, on doit éventuellement utilisé Fluent API.
        // https://learn.microsoft.com/en-us/ef/ef6/modeling/code-first/fluent/types-and-properties
        // Nous allons couvrir ce sujet plus tard dans la session
        public string? WinnerUserId { get; set; }
        public string UserAId { get; set; }
        public string UserBId { get; set; }

        private MatchPlayerData? _playerDataA;
        private MatchPlayerData? _playerDataB;

        public virtual MatchPlayerData PlayerDataA
        {
            get => _playerDataA!;
            set
            {
                _playerDataA = value;
                LinkPlayers();
            }
        }

        public virtual MatchPlayerData PlayerDataB
        {
            get => _playerDataB!;
            set
            {
                _playerDataB = value;
                LinkPlayers();
            }
        }

        private void LinkPlayers()
        {
            if (_playerDataA != null && _playerDataB != null)
            {
                _playerDataA.OpposingPlayerData = _playerDataB;
                _playerDataB.OpposingPlayerData = _playerDataA;
            }
        }
    }
}

