using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.Models;

namespace WebApi.Services
{
    public class DeckService
    {
        private ApplicationDbContext _dbContext;
        private PlayersService _playersService;

        public DeckService(ApplicationDbContext dbContext, PlayersService playersService)
        {
            _dbContext = dbContext;
            _playersService = playersService;
        }

        public List<Deck> GetPlayerDecks(string userId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);
            return _dbContext.Decks
                .Where(d => d.PlayerID == player.Id)
                .Include(d => d.DeckCards!)
                    .ThenInclude(dc => dc.OwnedCard!)
                        .ThenInclude(oc => oc.Card)
                .OrderByDescending(d => d.IsCurrent)
                .ToList();
        }

        public Deck CreateStartingDeck(string userId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);
            var ownedCards = _dbContext.OwnedCards.Where(oc => oc.PlayerId == player.Id).ToList();

            Deck deck = new Deck()
            {
                Name = "Depart",
                PlayerID = player.Id,
                IsCurrent = true,
                DeckCards = ownedCards.Select(oc => new DeckCard { OwnedCardId = oc.Id }).ToList()
            };

            _dbContext.Decks.Add(deck);
            _dbContext.SaveChanges();
            return deck;
        }

        public Deck CreateDeck(string name, string userId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);
            var gameConfig = _dbContext.GameConfigs.First();
            var currentDeckCount = _dbContext.Decks.Count(d => d.PlayerID == player.Id);
            if (currentDeckCount >= gameConfig.NbDecksMax)
            {
                throw new InvalidOperationException("Le nombre maximum de decks est atteint.");
            }
                
            Deck deck = new Deck()
            {
                Name = name,
                PlayerID = player.Id,
                IsCurrent = false,
                DeckCards = new List<DeckCard>()
            };
            _dbContext.Decks.Add(deck);
            _dbContext.SaveChanges();
            return deck;
        }

        public Deck? GetCurrentDeck(string userId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);
            return _dbContext.Decks
                .Include(d => d.DeckCards)
                    .ThenInclude(dc => dc.OwnedCard)
                        .ThenInclude(oc => oc.Card)
                .FirstOrDefault(d => d.PlayerID == player.Id && d.IsCurrent);
        }

        public bool MakeCurrentDeck(int deckId, string userId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);
            var deck = _dbContext.Decks.FirstOrDefault(d => d.Id == deckId && d.PlayerID == player.Id);
            if (deck == null) return false;

            var currentDeck = _dbContext.Decks.FirstOrDefault(d => d.PlayerID == player.Id && d.IsCurrent);
            if (currentDeck != null) currentDeck.IsCurrent = false;

            deck.IsCurrent = true;

            _dbContext.SaveChanges();
            return true;
        }

        public List<OwnedCard> GetAddableCards(string userId, int deckId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);
            var ownedCardIdsInDeck = _dbContext.DeckCards
                .Where(dc => dc.DeckId == deckId)
                .Select(dc => dc.OwnedCardId)
                .ToList();

            return _dbContext.OwnedCards
                .Include(oc => oc.Card)
                .Where(oc => oc.PlayerId == player.Id && !ownedCardIdsInDeck.Contains(oc.Id))
                .ToList();
        }

        public bool AddCardToDeck(int deckId, int ownedCardId, string userId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);
            var gameConfig = _dbContext.GameConfigs.First();
            var currentCardCount = _dbContext.DeckCards.Count(dc => dc.DeckId == deckId);
            if (currentCardCount >= gameConfig.NbCardsMaxByDeck) return false;
 
            var deck = _dbContext.Decks.Include(d => d.DeckCards).FirstOrDefault(d => d.Id == deckId);

            if (deck == null || deck.PlayerID != player.Id) return false;
            if (deck.DeckCards.Any(dc => dc.OwnedCardId == ownedCardId)) return false;

            var ownedCard = _dbContext.OwnedCards.FirstOrDefault(oc => oc.Id == ownedCardId && oc.PlayerId == player.Id);
            if (ownedCard == null) return false;

            

            _dbContext.DeckCards.Add(new DeckCard { DeckId = deckId, OwnedCardId = ownedCardId });
            _dbContext.SaveChanges();
            return true;
        }

        public bool DeleteDeck(int deckId, string userId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);
            var deck = _dbContext.Decks.FirstOrDefault(d => d.Id == deckId && d.PlayerID == player.Id);
            if (deck == null) return false;

            if (deck.IsCurrent) return false;

            _dbContext.Decks.Remove(deck);
            _dbContext.SaveChanges();
            return true;
        }

        public bool RemoveCardFromDeck(int deckId, int ownedCardId, string userId)
        {
            Player player = _playersService.GetPlayerFromUserId(userId);

            var deck = _dbContext.Decks
                .Include(d => d.DeckCards)
                .FirstOrDefault(d => d.Id == deckId && d.PlayerID == player.Id);

            if (deck == null) return false;

            var deckCard = _dbContext.DeckCards.FirstOrDefault(dc => dc.DeckId == deckId && dc.OwnedCardId == ownedCardId);
            if (deckCard == null) return false;

            _dbContext.DeckCards.Remove(deckCard);
            _dbContext.SaveChanges();
            return true;
        }
    }
}
