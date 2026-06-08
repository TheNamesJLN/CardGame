using WebApi.Combat;
using Models.Models;
using Tests.Combat;
using Moq;
using WebApi.Services;

namespace Tests.Services
{
    [TestClass]
    public class PowerTests : BaseTests
    {
        public PowerTests()
        {
        }

        [TestInitialize]
        public void Init()
        {
            base.Init();
        }

        [TestMethod]
        public void FirstStrikeAttacks()
        {
            Power firstStrikePower = new Power
            {
                Id = Power.FIRST_STRIKE_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = firstStrikePower,
                Card = _cardA
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };

            // On réduit le Health de la carte B pour que la carte meurt
            _playableCardB.Health = _playableCardA.Attack;

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            // La carte A n'a pas été blessé car elle a attaqué et tué son advesaire avant qu'il n'est eu
            // le temps de réagir
            Assert.AreEqual(_cardA.Health, _playableCardA.Health);
            Assert.AreEqual(0, _playableCardB.Health);
        }

        [TestMethod]
        public void FirstStrikeAttackWithoutKill()
        {
            Power firstStrikePower = new Power
            {
                Id = Power.FIRST_STRIKE_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = firstStrikePower,
                Card = _cardA
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            // FirstStrike n'a aucun effet si l'attaquant ne tue pas le défenseur
            // Les deux cartes ont été blessées normalement
            Assert.AreEqual(_cardA.Health - _playableCardB.Attack, _playableCardA.Health);
            Assert.AreEqual(_cardB.Health - _playableCardA.Attack, _playableCardB.Health);
        }

        [TestMethod]
        public void FirstStrikeNeSertARienPourLaDefense()
        {
            Power firstStrikePower = new Power
            {
                Id = Power.FIRST_STRIKE_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = firstStrikePower,
                Card = _cardB
            };

            _cardB.CardPowers = new List<CardPower> { cardPower };

            // On réduit le Health de la carte A pour que la carte meurt
            _playableCardA.Health = _playableCardB.Attack;

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            // FirstStrike n'a aucun effet si il est sur le défenseur
            Assert.AreEqual(0, _playableCardA.Health);
            Assert.AreEqual(_cardB.Health - _playableCardA.Attack, _playableCardB.Health);
        }

        [TestMethod]
        public void ThornsAttackSimple()
        {
            Power thornsPower = new Power
            {
                Id = Power.THORNS_ID
            };

            // On donne le pouvoir Thorn au défenseur
            CardPower cardPower = new CardPower
            {
                Power = thornsPower,
                Card = _cardB,
                Value = 1
            };
            _cardB.CardPowers = new List<CardPower> { cardPower };

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            Assert.AreEqual(_cardA.Health - _playableCardB.Attack - cardPower.Value, _playableCardA.Health);
            Assert.AreEqual(_cardB.Health - _playableCardA.Attack, _playableCardB.Health);

            AssertBothCardsStillOnBattlefield();
        }

        [TestMethod]
        public void ThornsAttackAvecDesDegatsSuffisantPourTuerAttaquant()
        {
            Power thornsPower = new Power
            {
                Id = Power.THORNS_ID
            };

            // On donne le pouvoir Thorn au défenseur
            CardPower cardPower = new CardPower
            {
                Power = thornsPower,
                Card = _cardB,
                // On veut être certain que l'attaquant meurt par Thorns pendant le test
                Value = _cardA.Health
            };
            _cardB.CardPowers = new List<CardPower> { cardPower };

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            Assert.AreEqual(1, _opposingPlayerData.Health);
            Assert.AreEqual(1, _currentPlayerData.Health);

            // Si l'attaquant meurt par les dégâts de Thorns, il n'a pas le temps de commencer à se battre et le défenseur ne reçoit aucun dégât
            Assert.AreEqual(_cardA.Health - cardPower.Value, _playableCardA.Health);
            Assert.AreEqual(_cardB.Health, _playableCardB.Health);

            // 
            AssertCurrentPlayerCardDied();
        }

        [TestMethod]
        public void ThornsSertARienPourUneAttaque()
        {
            Power thornsPower = new Power
            {
                Id = Power.THORNS_ID
            };

            // On donne le pouvoir Thorn a l'attaquant
            CardPower cardPower = new CardPower
            {
                Power = thornsPower,
                Card = _cardA,
                Value = 3
            };
            _cardA.CardPowers = new List<CardPower> { cardPower };

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            // Les deux cartes ont simplement perdu les points de vues habituelles
            Assert.AreEqual(_cardA.Health - _playableCardB.Attack, _playableCardA.Health);
            Assert.AreEqual(_cardB.Health - _playableCardA.Attack, _playableCardB.Health);
        }

        [TestMethod]
        public void Heal()
        {
            Power healPower = new Power
            {
                Id = Power.HEAL_ID
            };

            // On donne le pouvoir Heal à l'attaquant
            CardPower cardPower = new CardPower
            {
                Power = healPower,
                Card = _cardB,
                Value = 3
            };
            _cardA.CardPowers = new List<CardPower> { cardPower };

            var damagedPlayableCard = new PlayableCard(_cardB)
            {
                Id = 3
            };

            // On retire 2 PVs à l'attaquant et 4 PVs à l'autre carte de l'attaquant
            _playableCardA.Health -= 2;
            damagedPlayableCard.Health -= 4;

            _currentPlayerData.BattleField.Add(_playableCardA);
            _currentPlayerData.BattleField.Add(damagedPlayableCard);

            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            // _playableCardA devrait avoir retrouvé ses points de vie initiaux            
            Assert.AreEqual(_cardA.Health - _playableCardB.Attack, _playableCardA.Health);
            Assert.AreEqual(_cardB.Health - _playableCardA.Attack, _playableCardB.Health);

            // damagePlayableCard devrait avoir été guéri de 3 de ses 4 de dégâts
            Assert.AreEqual(_cardB.Health - 1, damagedPlayableCard.Health);

            // Le damagedPlayableCard tue le joueur adverse car il n'y avait pas de carte pour le protéger
            Assert.AreEqual(0, _opposingPlayerData.Health);
            Assert.AreEqual(1, _currentPlayerData.Health);

            // Toutes les cartes sont encore en jeu
            Assert.AreEqual(2, _currentPlayerData.BattleField.Count);
            Assert.AreEqual(0, _currentPlayerData.Graveyard.Count);
            Assert.AreEqual(1, _opposingPlayerData.BattleField.Count);
            Assert.AreEqual(0, _opposingPlayerData.Graveyard.Count);
        }

        [TestMethod]
        public void AssertHasPowerFalseIfOtherIsOnCard()
        {
            Power otherPower = new Power
            {
                Id = Power.THORNS_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = otherPower,
                Card = _cardA
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };

            bool hasPower = _playableCardA.HasPower(Power.FIRST_STRIKE_ID);

            Assert.IsFalse(hasPower);
        }

        [TestMethod]
        public void GetPowerValue0IfOtherIsOnCard()
        {
            Power otherPower = new Power
            {
                Id = Power.THORNS_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = otherPower,
                Card = _cardA,
                Value = 5
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };

            int powerValue = _playableCardA.GetPowerValue(Power.FIRST_STRIKE_ID);

            Assert.AreEqual(0, powerValue);
        }

        [TestMethod]
        public void HasPowerTrueIfPowerSameId()
        {
            Power samePower = new Power
            {
                Id = Power.FIRST_STRIKE_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = samePower,
                Card = _cardA
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };

            bool hasPower = _playableCardA.HasPower(Power.FIRST_STRIKE_ID);

            Assert.IsTrue(hasPower);
        }

        [TestMethod]
        public void GetPowerValueGoodIdAndValue()
        {
            Power matchingPower = new Power
            {
                Id = Power.THORNS_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = matchingPower,
                Card = _cardA,
                Value = 7
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };

            int powerValue = _playableCardA.GetPowerValue(Power.THORNS_ID);

            Assert.AreEqual(cardPower.Value, powerValue);
        }

        [TestMethod]
        public void AttaqueBackstabSansMort()
        {
            Power backstabPower = new Power
            {
                Id = Power.BACKSTAB_ID
            };

            // Backstab avec une petite valeur pour faire en sorte qu'elle ne tue pas la cible
            CardPower cardPower = new CardPower
            {
                Power = backstabPower,
                Card = _cardA,
                Value = 1
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            // On vérifie que les deux joueurs commencent avec tous leurs points de vie pour être sûr que le bonus de Backstab s'applique
            AssertBothPlayersStillHaveFullHealth();

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            // La cible a perdu attaque + valeur de Backstab en points de vie
            Assert.AreEqual(_cardB.Health - _playableCardA.Attack - cardPower.Value, _playableCardB.Health);

            // L'attaquant perd les dégâts de riposte habituels
            Assert.AreEqual(_cardA.Health - _playableCardB.Attack, _playableCardA.Health);

            AssertBothCardsStillOnBattlefield();
        }
        [TestMethod]
        public void AttaqueBackstabTueDefenseur()
        {
            Power backstabPower = new Power
            {
                Id = Power.BACKSTAB_ID
            };

            // Backstab sur l'attaquant : attaque + value doit tuer la cible
            CardPower cardPower = new CardPower
            {
                Power = backstabPower,
                Card = _cardA,
                // On veut être certain que la cible meurt par l'attaque de l'attaquant et le bonus de Backstab pendant le test
                Value = _cardB.Health - _cardA.Attack
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };


            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            // La carte adverse est morte et déplacée au cimetière
            Assert.AreEqual(0, _opposingPlayerData.BattleField.Count);
            Assert.AreEqual(1, _opposingPlayerData.Graveyard.Count);
            Assert.AreEqual(0, _playableCardB.Health);

            // L'attaquant reçoit toujours les dégats de riposte (pas de FirstStrike ici)
            Assert.AreEqual(_cardA.Health - _playableCardB.Attack, _playableCardA.Health);

            AssertOpposingPlayerCardDied();
        }
        [TestMethod]
        public void BackstabNeSertARienPourLaDefense()
        {
            Power backstabPower = new Power
            {
                Id = Power.BACKSTAB_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = backstabPower,
                Card = _cardB,
                Value = 3
            };

            _cardB.CardPowers = new List<CardPower> { cardPower };

            // On réduit le Health de la carte A pour que la carte meurt
            _playableCardA.Health = _playableCardB.Attack;

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            // Backstab n'a aucun effet s'il est sur le défenseur
            Assert.AreEqual(0, _playableCardA.Health);
            Assert.AreEqual(_cardB.Health - _playableCardA.Attack, _playableCardB.Health);
        }

        [TestMethod]
        public void BackstabNeSActivePasSiDefenseurBlesse()
        {
            Power backstabPower = new Power
            {
                Id = Power.BACKSTAB_ID
            };

            CardPower cardPower = new CardPower
            {
                Power = backstabPower,
                Card = _cardA,
                // Backstab sur l'attaquant avec une valeur significative
                Value = 3
            };

            _cardA.CardPowers = new List<CardPower> { cardPower };

            // On blesse la carte défenseur avant l'attaque. Backstab ne doit pas s'activer car la cible n'a plus tous ses points de vie
            _playableCardB.Health -= 1;

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            // Vérification préalable de l'état du défenseur
            Assert.AreEqual(_cardB.Health - 1, _playableCardB.Health);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(_currentPlayerData.PlayerId, playerTurnEvent.PlayerId);

            // la cible ne perd que les points d'attaque normaux. Donc, BackstabEvent ne s'est pas activé
            Assert.AreEqual(_cardB.Health - 1 - _playableCardA.Attack, _playableCardB.Health);

            // L'attaquant reçoit la riposte normale.
            Assert.AreEqual(_cardA.Health - _playableCardB.Attack, _playableCardA.Health);

            AssertBothCardsStillOnBattlefield();
        }

        // Chaos : inverse l'attaque et la défense (health) de toutes les cartes en jeu avant l'attaque.
        [TestMethod]
        public void ChaosInverseAttackAndHealthForAllCards()
        {
            _playableCardA.Attack = 1;
            _playableCardA.Health = 7;

            Power chaosPower = new Power { Id = Power.CHAOS_ID };
            CardPower cardPower = new CardPower { Power = chaosPower, Card = _cardA };
            _cardA.CardPowers = new List<CardPower> { cardPower };

            _currentPlayerData.BattleField.Add(_playableCardA);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(1, _playableCardA.Health);
            Assert.AreEqual(7, _playableCardA.Attack);
        }

        [TestMethod]
        public void ChaosEnsuresCardsDealCombatDamageBasedOnInvertedStats()
        {
            // A original: 10 Attaque, 5 Vie => Inversé par Chaos: 5 Attaque, 10 Vie
            _playableCardA.Attack = 10;
            _playableCardA.Health = 5;

            // B original: 6 Attaque, 1 Vie => Inversé par Chaos: 1 Attaque, 6 Vie
            _playableCardB.Attack = 6;
            _playableCardB.Health = 1;

            Power chaosPower = new Power { Id = Power.CHAOS_ID };
            CardPower cardPower = new CardPower { Power = chaosPower, Card = _cardA };
            _cardA.CardPowers = new List<CardPower> { cardPower };

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            // Après le combat:
            // A devrait subir 1 dégat de B => 10 Vie - 1 = 9
            // B devrait subir 5 dégats de A => 6 Vie - 5 = 1
            Assert.AreEqual(9, _playableCardA.Health);
            Assert.AreEqual(1, _playableCardB.Health);

            // Verifier que la carte est bien encore sur le battlefield
            Assert.IsTrue(_opposingPlayerData.BattleField.Contains(_playableCardB));
            Assert.IsTrue(_currentPlayerData.BattleField.Contains(_playableCardA));
        }

        [TestMethod]
        public void ChaosKillsCardsWith0AttackInstantly()
        {
            Power chaosPower = new Power { Id = Power.CHAOS_ID };
            CardPower cardPower = new CardPower { Power = chaosPower, Card = _cardA };
            _cardA.CardPowers = new List<CardPower> { cardPower };

            var zeroAttackCardAlly = new PlayableCard(new Card { Attack = 0, Health = 5 }) { Id = 99 };
            var zeroAttackCardEnemy = new PlayableCard(new Card { Attack = 0, Health = 4 }) { Id = 100 };
            
            _currentPlayerData.BattleField.Add(zeroAttackCardAlly);
            _opposingPlayerData.BattleField.Add(zeroAttackCardEnemy);

            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.IsTrue(_currentPlayerData.Graveyard.Any(pc => pc.Id == zeroAttackCardAlly.Id), "Zero attack ally card should go to graveyard instantly");
            Assert.IsTrue(_opposingPlayerData.Graveyard.Any(pc => pc.Id == zeroAttackCardEnemy.Id), "Zero attack enemy card should go to graveyard instantly");
        }

        [TestMethod]
        public void PoisonAddsStatusToAttackedCardAndStacks()
        {
            Power poisonPower = new Power { Id = Power.POISON_ID };
            CardPower cp = new CardPower { Power = poisonPower, Card = _cardA, Value = 2 };
            _cardA.CardPowers = new List<CardPower> { cp };

            _playableCardB.Health = 20; // Donner bcp de pv pour ne pas mourir
            var originalHealthB = _playableCardB.Health;

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            // Joueur A attaque Joueur B. B reçoit Poison 2.
            var ev = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.IsTrue(_playableCardB.HasStatus(Status.POISON_STATUS_ID));
            Assert.AreEqual(2, _playableCardB.GetStatusValue(Status.POISON_STATUS_ID));
            
            // La vie de B devrait baisser de l'attaque de A (normal)
            Assert.AreEqual(originalHealthB - _playableCardA.Attack, _playableCardB.Health);

            // Simuler la fin de l'activation de B (le tour de B)
            var currentHealthBBeforeTurn = _playableCardB.Health;
            var turnB = new PlayerEndTurnEvent(_match, _opposingPlayerData, _currentPlayerData, NB_MANA_PER_TURN);
            
            // À la fin de son activation, B prend 2 de dégâts du poison
            // Sans tenir compte de l'attaque de B sur A, la vie de B devrait baisser de 2 = getStatusValue(POISON)
            Assert.AreEqual(currentHealthBBeforeTurn - _playableCardB.GetStatusValue(Status.POISON_STATUS_ID) - _playableCardA.Attack, _playableCardB.Health);

            var overCard = new PlayableCard(new Card()) { Id = 50 };
            overCard.Card.CardPowers = new List<CardPower> { new CardPower { Power = poisonPower, Card = overCard.Card, Value = 3 } };
            _currentPlayerData.BattleField.Clear(); // Retirer A pour éviter double attaque
            _currentPlayerData.BattleField.Add(overCard);

            // Joueur A attaque encore B, ajoutant 3 de Poison
            var ev2 = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);
            //verifier que la carte ne meure pas avant la fin du test
            Assert.IsTrue(_opposingPlayerData.BattleField.Contains(_playableCardB), "B ne devrait pas mourir avant la fin du test.");
            Assert.AreEqual(5, _playableCardB.GetStatusValue(Status.POISON_STATUS_ID), "Le poison devrait s'additionner.");
        }

        [TestMethod]
        public void PoisonKillsCardAtStartOfItsActivation()
        {
            _playableCardA.Attack = 0; // Pas de degat d'attaque direct pour isoler le poison
            _playableCardA.Health = 10;
            
            Power poisonPower = new Power { Id = Power.POISON_ID };
            CardPower cp = new CardPower { Power = poisonPower, Card = _cardA, Value = 5 }; // Poison 5
            _cardA.CardPowers = new List<CardPower> { cp };

            _playableCardB.Attack = 1;
            _playableCardB.Health = 5; 

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            // Tour 1: A attaque B -> B reçoit Poison 5
            var turn1 = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);
            
            Assert.IsTrue(_playableCardB.HasStatus(Status.POISON_STATUS_ID));
            Assert.AreEqual(5, _playableCardB.Health, "B ne perd pas de vie suite à l'attaque (puisque attaque = 0).");
            
            // Tour 2: B agit, et à la fin de son activation, subit les 5 dégâts du poison -> Mort.
            var turn2 = new PlayerEndTurnEvent(_match, _opposingPlayerData, _currentPlayerData, NB_MANA_PER_TURN);
            //verfifier que carte A a encore 9 pv
            Assert.AreEqual(9, _playableCardA.Health, "A devrait avoir 9 PVs après l'attaque de B.");
            Assert.IsTrue(_opposingPlayerData.Graveyard.Any(c => c.Id == _playableCardB.Id), "B devrait mourir du poison à la fin de son activation.");
        }
        
        [TestMethod]
        public void StunnedPreventsActivationAndDecrementsValue()
        {
            Power stunnedPower = new Power { Id = Power.STUNNED_ID };
            CardPower cp = new CardPower { Power = stunnedPower, Card = _cardA, Value = 2 };
            _cardA.CardPowers = new List<CardPower> { cp };

            _currentPlayerData.BattleField.Add(_playableCardA);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            var turn1 = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);

            Assert.IsTrue(_playableCardB.HasStatus(Status.STUNNED_STATUS_ID));
            Assert.AreEqual(2, _playableCardB.GetStatusValue(Status.STUNNED_STATUS_ID));

            int healthA_BeforeOpposingTurn = _playableCardA.Health;

            var turn2 = new PlayerEndTurnEvent(_match, _opposingPlayerData, _currentPlayerData, NB_MANA_PER_TURN);

            Assert.AreEqual(healthA_BeforeOpposingTurn, _playableCardA.Health);
            Assert.AreEqual(1, _playableCardB.GetStatusValue(Status.STUNNED_STATUS_ID));
        }

        [TestMethod]
        public void EarthquakeAsPlayCardEventDamagesAllCards()
        {
            var spellCard = new Card { Id = 100, Cost = 2, Health = 0, Attack = 0, IsSpell = true };
            var spellPlayable = new PlayableCard(spellCard) { Id = 100 };

            Power earthquakePower = new Power { Id = Power.EARTHQUAKE_ID };
            CardPower cp = new CardPower { Power = earthquakePower, Card = spellCard, Value = 2 };
            spellCard.CardPowers = new List<CardPower> { cp };
            spellPlayable.Card = spellCard;

            var allyCard = new PlayableCard(new Card { Health = 5, Attack = 2 }) { Id = 1 };
            var enemyCard = new PlayableCard(new Card { Health = 5, Attack = 2 }) { Id = 2 };

            _currentPlayerData.BattleField.Add(allyCard);
            _opposingPlayerData.BattleField.Add(enemyCard);

            _currentPlayerData.Hand.Add(spellPlayable);
            _currentPlayerData.Mana = 5;

            var playCardEvent = new PlayCardEvent(_currentPlayerData, spellPlayable);

            Assert.AreEqual(3, allyCard.Health);
            Assert.AreEqual(3, enemyCard.Health);

            Assert.IsTrue(_currentPlayerData.Graveyard.Any(c => c.Id == spellPlayable.Id), "Earthquake should be sent to Graveyard after being played as a spell.");
            Assert.IsFalse(_currentPlayerData.BattleField.Any(c => c.Id == spellPlayable.Id), "Earthquake should not remain on the BattleField.");
        }

        [TestMethod]
        public void RandomPainAsPlayCardEventDealsRandomDamageToOpposingCard()
        {
            var spellCard = new Card { Id = 101, Cost = 2, Health = 0, Attack = 0, IsSpell = true };
            var spellPlayable = new PlayableCard(spellCard) { Id = 101 };

            Power rpPower = new Power { Id = Power.RANDOM_PAIN_ID };
            CardPower cp = new CardPower { Power = rpPower, Card = spellCard }; 
            spellCard.CardPowers = new List<CardPower> { cp };
            spellPlayable.Card = spellCard;

            var enemyCard1 = new PlayableCard(new Card { Health = 10, Attack = 2 }) { Id = 1 };
            var enemyCard2 = new PlayableCard(new Card { Health = 10, Attack = 2 }) { Id = 2 };

            _opposingPlayerData.BattleField.Add(enemyCard1);
            _opposingPlayerData.BattleField.Add(enemyCard2);

            _currentPlayerData.Hand.Add(spellPlayable);
            _currentPlayerData.Mana = 5;

            var mockRandomProvider = new Mock<IRandomNumberGenerator>();
            // Configurer le sequence pour le test: 
            // 1er .Next pour choisir l'index de la cible parmi les adversaires : index 1 -> enemyCard2 
            // 2eme .Next pour choisir les dégâts entre 1 et 6 inclus : 6 dégâts
            mockRandomProvider.SetupSequence(r => r.Next(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(1)
                .Returns(6);

            var playCardEvent = new PlayCardEvent(_currentPlayerData, spellPlayable, mockRandomProvider.Object);

            Assert.AreEqual(10, enemyCard1.Health, "enemyCard1 ne devrait pas avoir pris de dégâts.");
            Assert.AreEqual(4, enemyCard2.Health, "enemyCard2 devrait avoir pris exactement 6 de dégâts.");

            Assert.IsTrue(_currentPlayerData.Graveyard.Any(c => c.Id == spellPlayable.Id), "Random Pain should be sent to Graveyard after being played as a spell.");
            Assert.IsFalse(_currentPlayerData.BattleField.Any(c => c.Id == spellPlayable.Id), "Random Pain should not remain on the BattleField.");
        }

        [TestMethod]
        public void RageIncreasesAttackWhenDamaged()
        {
            Power ragePower = new Power { Id = Power.RAGE_ID };
            CardPower cp = new CardPower { Power = ragePower, Card = _cardB, Value = 1 };
            _cardB.CardPowers = new List<CardPower> { cp };

            var testCard = new PlayableCard(new Card { Health = 10, Attack = 1 }) { Id = 50 };

            _currentPlayerData.BattleField.Add(testCard);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            // testCard attacks B, B should receive damage and then increase its rage status by 1
            var playerTurnEvent = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);
            
            //verifier si le stauts est rendu a 1 (rage) avec CardDamageEvent
            Assert.IsTrue(_playableCardB.HasStatus(Status.RAGE_STATUS_ID), "Card B should have the RAGE status.");
            Assert.AreEqual(1, _playableCardB.GetStatusValue(Status.RAGE_STATUS_ID));
            
            //verifier si degats recu sont = status + playableCardA.Attack
            // Tour 2 : on fait attaquer B pour voir si ses dégâts incluent le status
            var currentHealthTestCard = testCard.Health;
            var turn2 = new PlayerEndTurnEvent(_match, _opposingPlayerData, _currentPlayerData, NB_MANA_PER_TURN);
            
            int expectedDamageToA = _playableCardB.Attack + 1; // attaque de base + 1 du status RAGE
            Assert.AreEqual(currentHealthTestCard - expectedDamageToA, testCard.Health, "A should have taken damage equal to B's attack + Rage status.");
        }

        [TestMethod]
        public void RageIncreasesAttackMultipleTimesWhenDamagedMultipleTimes()
        {
            Power ragePower = new Power { Id = Power.RAGE_ID };
            CardPower cp = new CardPower { Power = ragePower, Card = _cardB, Value = 1 };
            _cardB.CardPowers = new List<CardPower> { cp };

            var attacker1 = new PlayableCard(new Card { Health = 30, Attack = 1 }) { Id = 50 };

            _playableCardB.Health = 20; // Beaucoup de PVs

            _currentPlayerData.BattleField.Add(attacker1);
            _opposingPlayerData.BattleField.Add(_playableCardB);

            // Tour 1: attacker1 attaque B, B gagne 1 Rage
            var turn1 = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);
            
            //verifier si le stauts est rendu a 1 (rage)
            Assert.IsTrue(_playableCardB.HasStatus(Status.RAGE_STATUS_ID));
            Assert.AreEqual(1, _playableCardB.GetStatusValue(Status.RAGE_STATUS_ID));

            // Tour 2: B attaque attacker1, mais B va recevoir des points de dégâts en riposte (CardDamageEvent)
            var currentHealthAttacker = attacker1.Health;
            var turn2 = new PlayerEndTurnEvent(_match, _opposingPlayerData, _currentPlayerData, NB_MANA_PER_TURN);

            // Check les dégâts de ce tour (Attack + Rage à 1)
            int expectedDamageTurn2 = _playableCardB.Attack + 1;
            Assert.AreEqual(currentHealthAttacker - expectedDamageTurn2, attacker1.Health, "Attacker1 damage check after B acts.");

            // Le status devrait maintenant être à 2 car B a pris des dégâts de riposte
            Assert.AreEqual(2, _playableCardB.GetStatusValue(Status.RAGE_STATUS_ID));
            
            // Tour 3: attacker1 attaque B de nouveau (le statut va monter à 3)
            currentHealthAttacker = attacker1.Health;
            var turn3 = new PlayerEndTurnEvent(_match, _currentPlayerData, _opposingPlayerData, NB_MANA_PER_TURN);
            
            // attacker1 a subi la riposte de B de 2 (Attack + Rage à 2)
            int expectedRiposteDamageTurn3 = _playableCardB.Attack + 2;
            Assert.AreEqual(currentHealthAttacker - expectedRiposteDamageTurn3, attacker1.Health, "Attacker1 riposte damage check.");
            
            Assert.AreEqual(3, _playableCardB.GetStatusValue(Status.RAGE_STATUS_ID));

            // Tour 4: B attaque attacker1 avec sa nouvelle force
            currentHealthAttacker = attacker1.Health;
            var turn4 = new PlayerEndTurnEvent(_match, _opposingPlayerData, _currentPlayerData, NB_MANA_PER_TURN);
            
            // Le statut RAGE monte encore à 4 après la riposte d'attacker1
            Assert.AreEqual(4, _playableCardB.GetStatusValue(Status.RAGE_STATUS_ID));

            // Vérifier que attacker1 a bien reçu les dégâts incluant la rage (qui était à 3 au moment de l'attaque)
            int expectedDamageToAttacker1 = _playableCardB.Attack + 3;
            Assert.AreEqual(currentHealthAttacker - expectedDamageToAttacker1, attacker1.Health, "Attacker1 should have taken damage equal to B's attack + Rage status at value 3.");

            // verifier si la vie de attacker 1 est toujours > 0
            Assert.IsTrue(attacker1.Health > 0, "Attacker1 should still be alive.");
        }
    }
}