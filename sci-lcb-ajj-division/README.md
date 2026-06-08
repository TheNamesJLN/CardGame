# Super Cartes Infinies

## Diagramme

```mermaid
classDiagram
    direction RL
    Player "0..1" -- "1..1" IdentityUser
    MatchPlayerData "0..n" -- "1..1" Player
    Match "1..1" -- "2..2" MatchPlayerData
    PlayableCard "0..n" -- "1..1" MatchPlayerData : Hand/CardsPile/Graveyard/BattleField
    Card "0..n"  -- "1..1" PlayableCard
    Player "1..1" -- "0..n" OwnedCards
    OwnedCards "0..n" -- "1..1" Card
    Card "1..1" -- "0..n" StartingCard
    Card "1..1" -- "0..n" CardPower
    Power "1..1" -- "0..n" CardPower
    Player "1..1"--"1..n" Deck
    OwnedCards "1..1" -- "0..n" DeckOwnedCards
    Deck "1..1" -- "0..n" DeckOwnedCards
    
    class GameConfig{
      int Id
      int NbCardsToDraw
      int ManaByTurn
      int NbDecksMax
      int NbCardsMaxByDeck
    }

    class StartingCard{
      int Id
      &lt;FK&gt;int CardId
    }

    class OwnedCards{
      int Id
      &lt;FK&gt;int CardId
      &lt;FK&gt;int PlayerId
    }

    class IdentityUser{
      string Id
      Reste des champs...
    }

    class Player{
      int Id
      string Name
      string Profile
      &lt;FK&gt;string UserId
    }

    class Match{
      int Id
      bool IsPlayerATurn
      bool IsMatchCompleted
      string WinnerUserId
      string UserAId
      string UserBId
      &lt;FK&gt;int PlayerDataAId
      &lt;FK&gt;int PlayerDataBId
    }

    class MatchPlayerData{
      int Id
      int Health
      int Mana
      &lt;FK&gt;int PlayerId
    }

    class PlayableCard{
      int Id
      int Health
      int Mana
      &lt;FK&gt;int CardId
      &lt;FK&gt;int MatchPlayerDataId
      &lt;FK&gt;int MatchPlayerDataId1
      &lt;FK&gt;int MatchPlayerDataId2
      &lt;FK&gt;int MatchPlayerDataId3
      HasPower(int powerId) bool
      GetPowerValue(int powerId) int
    }

    class Card{
      int Id
      string Name
      int Attack
      int Health
      int Cost
      string ImageURL
    }

    class Power{
      int Id
      string Name
      string Description
      string IconURL
    }

    class CardPower {
      int Id
      &lt;FK&gt;int CardId
      &lt;FK&gt;int PowerId
      int Value
    }

    class Deck {
      int Id
      string Name
      &lt;FK&gt;int PlayerId
      bool IsCurrentDeck
    }
    class DeckOwnedCards {
      &lt;FK&gt;int OwnedCardsId
      &lt;FK&gt;int DeckId
    }

```
