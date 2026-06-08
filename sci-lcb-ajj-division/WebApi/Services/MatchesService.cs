using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.Models;
using Models.Models.Dtos;
using WebApi.Combat;

namespace WebApi.Services
{
	public class MatchesService
    {
        private WaitingUserService _waitingUserService;
        private PlayersService _playersService;
        private CardsService _cardsService;
        private MatchConfigurationService _matchConfigurationService;
        private ApplicationDbContext _dbContext;

        public MatchesService(ApplicationDbContext context, WaitingUserService waitingUserService, PlayersService playersService, CardsService cardsService, MatchConfigurationService matchConfigurationService)        {
            _dbContext = context;
            _waitingUserService = waitingUserService;
            _playersService = playersService;
            _cardsService = cardsService;
            _matchConfigurationService = matchConfigurationService;
        }

        // Cette fonction est assez flexible car elle peut simplement être appeler lorsqu'un user veut jouer un match
        // Si le user a déjà un match en cours (Un match qui n'est pas terminé), on lui retourne l'information pour ce match
        // Sinon on utilise le WaitingUserService pour essayer de trouver un autre user ou nous mettre en attente
        public async Task<JoiningMatchData?> JoinMatch(string userId, string? connectionId, int? specificMatchId)
        {
            // Vérifier si le match n'a pas déjà été démarré (de façon plus générale, retourner un match courant si le joueur y participe)
            List<Match> matches = await _dbContext.Matches
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.CardsPile).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.Hand).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.BattleField).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.Graveyard).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.CardsPile).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.Hand).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.BattleField).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.Graveyard).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Where(m => m.IsMatchCompleted == false && (m.UserAId == userId || m.UserBId == userId))
                .ToListAsync();

            if(matches.Count() > 1)
            {
                throw new Exception("A player should never be playing 2 matches at the same time!");
            }

            Match? match = null;
            Player? playerA = null;
            Player? playerB = null;
            string otherPlayerConnectionId = null;

            // Le joueur est dans un match en cours
            if (matches.Count() == 1)
            {
                match = matches.First();
                if(specificMatchId != null && specificMatchId != match.Id )
                {
                    match = null;
                }
                else
                {
                    playerA = _playersService.GetPlayerFromUserId(match.UserAId);
                    playerB = _playersService.GetPlayerFromUserId(match.UserBId);
                }
            }
            // Si on veut rejoindre un match en particulier, on ne se met pas en file
            else if(specificMatchId == null)
            {
                UsersReadyForAMatch? pairOfUsers = await _waitingUserService.LookForWaitingUser(userId, connectionId);

                if (pairOfUsers != null)
                {
                    playerA = _playersService.GetPlayerFromUserId(pairOfUsers.UserAId);
                    playerB = _playersService.GetPlayerFromUserId(pairOfUsers.UserBId);

                    // Création d'un nouveau match
                    IEnumerable<Card> cards = _cardsService.GetAllCards();
                    match = new Match(playerA, playerB);
                    otherPlayerConnectionId = pairOfUsers.UserAConnectionId;

                    _dbContext.Update(match);
                    _dbContext.SaveChanges();
                }
            }

            if(match != null) { 
                match.PlayerDataA.BattleField = match.PlayerDataA.GetOrderedBattleField().ToList();
                match.PlayerDataB.BattleField = match.PlayerDataB.GetOrderedBattleField().ToList();
                return new JoiningMatchData
                {
                    Match = match,
                    PlayerA = playerA!,
                    PlayerB = playerB!,
                    OtherPlayerConnectionId = otherPlayerConnectionId,
                    IsStarted = otherPlayerConnectionId == null
                };
            }

            return null;
        }

        public async Task<bool> StopJoiningMatch(string connectionId)
        {
            bool stoppedWaiting = await _waitingUserService.StopWaitingUser(connectionId);

            return stoppedWaiting;
        }

        // L'action retourne le json de l'event de création de match (StartMatchEvent)
        public async Task<StartMatchEvent> StartMatch(string currentUserId, Match match)
        {
            if ((match.UserAId == currentUserId) != match.IsPlayerATurn)
                throw new Exception("Ce n'est pas le tour de ce joueur");

            MatchPlayerData currentPlayerData;
            MatchPlayerData opposingPlayerData;

            if (match.UserAId == currentUserId)
            {
                currentPlayerData = match.PlayerDataA;
                opposingPlayerData = match.PlayerDataB;
            }
            else
            {
                currentPlayerData = match.PlayerDataB;
                opposingPlayerData = match.PlayerDataA;
            }

            int nbCardsToDraw = _matchConfigurationService.GetNbCardsToDraw();
            int nbManaPerTurn = _matchConfigurationService.GetNbManaPerTurn();
            var startMatchEvent = new StartMatchEvent(match, currentPlayerData, opposingPlayerData, nbCardsToDraw, nbManaPerTurn);
            
            await _dbContext.SaveChangesAsync();

            return startMatchEvent;
        }

        public async Task<PlayerEndTurnEvent> EndTurn(string userId, int matchId)
        {
            Match? match = await _dbContext.Matches.FindAsync(matchId);

            if (match == null)
                throw new Exception("Impossible de trouver le match");

            if (match.IsMatchCompleted)
                throw new Exception("Le match est déjà terminé");

            if (match.UserAId != userId && match.UserBId != userId)
                throw new Exception("Le joueur n'est pas dans ce match");

            if ((match.UserAId == userId) != match.IsPlayerATurn)
                throw new Exception("Ce n'est pas le tour de ce joueur");

            MatchPlayerData currentPlayerData;
            MatchPlayerData opposingPlayerData;

            if (match.UserAId == userId)
            {
                currentPlayerData = match.PlayerDataA;
                opposingPlayerData = match.PlayerDataB;
            }
            else
            {
                currentPlayerData = match.PlayerDataB;
                opposingPlayerData = match.PlayerDataA;
            }

            int nbManaPerTurn = _matchConfigurationService.GetNbManaPerTurn();
            var playerEndTurnEvent = new PlayerEndTurnEvent(match, currentPlayerData, opposingPlayerData, nbManaPerTurn);

            await _dbContext.SaveChangesAsync();

            return playerEndTurnEvent;
        }

        public async Task<SurrenderEvent> Surrender(string userId, int matchId)
        {
            Match? match = await _dbContext.Matches.FindAsync(matchId);

            if (match == null)
                throw new Exception("Impossible de trouver le match");

            if (match.IsMatchCompleted)
                throw new Exception("Le match est déjà terminé");

            if (match.UserAId != userId && match.UserBId != userId)
                throw new Exception("Le joueur n'est pas dans ce match");

            MatchPlayerData currentPlayerData;
            MatchPlayerData opposingPlayerData;

            if (match.UserAId == userId)
            {
                currentPlayerData = match.PlayerDataA;
                opposingPlayerData = match.PlayerDataB;
            }
            else
            {
                currentPlayerData = match.PlayerDataB;
                opposingPlayerData = match.PlayerDataA;
            }

            var surrenderEvent = new SurrenderEvent(match, currentPlayerData, opposingPlayerData);

            await _dbContext.SaveChangesAsync();

            return surrenderEvent;
        }

        public async Task<JoiningMatchData> GetMatchData(int matchId)
        {
            var match = await _dbContext.Matches
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.CardsPile).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.Hand).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.BattleField).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.Graveyard).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.CardsPile).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.Hand).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.BattleField).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.Graveyard).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .FirstAsync(m => m.Id == matchId);

            var playerA = await _dbContext.Players.FirstAsync(p => p.UserId == match.UserAId);
            var playerB = await _dbContext.Players.FirstAsync(p => p.UserId == match.UserBId);

            return new JoiningMatchData
            {
                Match = match,
                PlayerA = playerA,
                PlayerB = playerB,
                IsStarted = true,
                OtherPlayerConnectionId = null
            };
        }

        public async Task<PlayCardEvent> PlayCard(string userId, int matchId, int playableCardId)
        {
            var match = await _dbContext.Matches
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.CardsPile).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.Hand).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.BattleField).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataA).ThenInclude(pd => pd.Graveyard).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.CardsPile).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.Hand).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.BattleField).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .Include(m => m.PlayerDataB).ThenInclude(pd => pd.Graveyard).ThenInclude(pc => pc.Card).ThenInclude(c => c.CardPowers)
                .FirstOrDefaultAsync(m => m.Id == matchId);

            if (match == null)
                throw new Exception("Impossible de trouver le match");

            if (match.IsMatchCompleted)
                throw new Exception("Le match est déjà terminé");

            if (match.UserAId != userId && match.UserBId != userId)
                throw new Exception("Le joueur n'est pas dans ce match");

            if ((match.UserAId == userId) != match.IsPlayerATurn)
                throw new Exception("Ce n'est pas le tour de ce joueur");

            MatchPlayerData currentPlayerData = match.UserAId == userId ? match.PlayerDataA : match.PlayerDataB;

            PlayableCard? card = currentPlayerData.Hand.FirstOrDefault(c => c.Id == playableCardId);
            if (card == null)
                throw new Exception("La carte n'est pas dans la main");

            if (currentPlayerData.Mana < card.Card.Cost)
                throw new Exception("Pas assez de mana");

            var playCardEvent = new PlayCardEvent(currentPlayerData, card);
            
            await _dbContext.SaveChangesAsync();

            return playCardEvent;
        }
    }
}

