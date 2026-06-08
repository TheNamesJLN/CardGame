using Microsoft.AspNetCore.Identity;
using Models.Models;
using static System.Net.WebRequestMethods;

namespace Models.Data
{
    public class Seed
    {
        public Seed() { }

        public static Status[] SeedStatuses()
        {
            return
            [
                new Status
                {
                    Id = Status.POISON_STATUS_ID,
                    Name = "POISONED",
                    Description = "A poisoned card loses health equal to its poison value at the end of its activation.",
                    IconURL = "https://api.iconify.design/game-icons/poison.svg?color=white"
                },
                new Status
                {
                    Id = Status.STUNNED_STATUS_ID,
                    Name = "STUNNED",
                    Description = "A stunned card skips its activation and the stun value decreases by 1.",
                    IconURL = "https://api.iconify.design/game-icons/stun-grenade.svg?color=white"
                },
                new Status
                {
                    Id = Status.RAGE_STATUS_ID,
                    Name = "RAGE",
                    Description = "Rage increases a card's attack damage by its rage value.",
                    IconURL = "https://api.iconify.design/game-icons/fist.svg?color=white"
                }
            ];
        }

        public static Power[] SeedPowers()
        {
            return
            [
                new Power
                {
                    Id = Power.FIRST_STRIKE_ID,
                    Name = "FIRST STRIKE",
                    Description = "Permet à une carte d’attaquer en \"premier\" et de ne pas recevoir de dégât si elle tue la carte de l’adversaire. (Fonctionne uniquement à l’attaque, pas à la défense)",
                    IconURL = "https://api.iconify.design/game-icons/bloody-sword.svg?color=white"
                },
                new Power
                {
                    Id = Power.THORNS_ID,
                    Name = "THORNS",
                    Description = "Thorns X lorsqu'une carte défend, elle inflige X de dégâts AVANT de recevoir des dégâts. Si l'attaquant est tué par ces dégâts, l’attaque s’arrête et le défenseur ne reçoit pas de dégâts.",
                    IconURL = "https://api.iconify.design/game-icons/spiked-shell.svg?color=white"
                },
                new Power
                {
                    Id = Power.HEAL_ID,
                    Name = "HEAL",
                    Description = "Heal X soigne les cartes alliées de X incluant elle-même AVANT d’attaquer (mais les cartes ne peuvent pas avoir plus de health qu’au départ.)",
                    IconURL = "https://api.iconify.design/game-icons/health-normal.svg?color=white"
                },
                new Power
                {
                    Id = Power.BACKSTAB_ID,
                    Name = "BACKSTAB",
                    Description = "Backstab X permet à une carte d’infliger X de dégâts supplémentaires si elle attaque une carte qui a tous ces points de vie, c'est-à-dire si elle est indemne.",
                    IconURL = "https://api.iconify.design/game-icons/smoke-bomb.svg?color=white"
                },
                new Power
                {
                    Id = Power.CHAOS_ID,
                    Name = "CHAOS",
                    Description = "Chaos inverse l'attaque et la défense de toutes les cartes sur le battlefield avant l'attaque.",
                    IconURL = "https://api.iconify.design/game-icons/chaos-star.svg?color=white"
                },
                new Power
                {
                    Id = Power.POISON_ID,
                    Name = "POISON",
                    Description = "Poison X ajoute X de poison à la carte attaquée. Le poison inflige ensuite ses dégâts à la fin de l'activation de la carte.",
                    IconURL = "https://api.iconify.design/game-icons/poison-bottle.svg?color=white"
                },
                new Power
                {
                    Id = Power.STUNNED_ID,
                    Name = "STUNNED",
                    Description = "Stunned X empêche une carte d'agir et diminue sa valeur de 1 à chaque activation ratée.",
                    IconURL = "https://api.iconify.design/game-icons/star-struck.svg?color=white"
                },
                new Power
                {
                    Id = Power.EARTHQUAKE_ID,
                    Name = "EARTHQUAKE",
                    Description = "Earthquake X inflige X dégâts à toutes les cartes en jeu.",
                    IconURL = "https://api.iconify.design/game-icons/earth-crack.svg?color=white"
                },
                new Power
                {
                    Id = Power.RANDOM_PAIN_ID,
                    Name = "RANDOM PAIN",
                    Description = "Random Pain inflige 1 à 6 dégâts à une carte adverse aléatoire.",
                    IconURL = "https://api.iconify.design/game-icons/dice-six-faces-six.svg?color=white"
                },
                new Power
                {
                    Id = Power.RAGE_ID,
                    Name = "RAGE",
                    Description = "Rage augmente les dégâts d'attaque d'une carte selon sa valeur de rage.",
                    IconURL = "https://api.iconify.design/game-icons/angry-eyes.svg?color=white"
                }

            ];
        }

        public static CardPower[] SeedCardPowers()
        {
            return
            [
                new CardPower
                {
                    Id = 1,
                    CardId = 1,
                    PowerId = Power.FIRST_STRIKE_ID,
                    Value = 1
                },
                new CardPower
                {
                    Id = 2,
                    CardId = 2,
                    PowerId = Power.THORNS_ID,
                    Value = 1
                },
                new CardPower
                {
                    Id = 3,
                    CardId = 3,
                    PowerId = Power.HEAL_ID,
                    Value = 2
                },
                new CardPower
                {
                    Id = 4,
                    CardId = 4,
                    PowerId = Power.BACKSTAB_ID,
                    Value = 1
                },
                new CardPower
                {
                    Id = 10,
                    CardId = 105,
                    PowerId = Power.POISON_ID,
                    Value = 2
                },
                new CardPower
                {
                    Id = 11,
                    CardId = 106,
                    PowerId = Power.STUNNED_ID,
                    Value = 2
                },
                new CardPower
                {
                    Id = 12,
                    CardId = 107,
                    PowerId = Power.RAGE_ID,
                    Value = 1
                },
                new CardPower
                {
                    Id = 13,
                    CardId = 108,
                    PowerId = Power.CHAOS_ID,
                    Value = 1
                },
                new CardPower
                {
                    Id = 14,
                    CardId = 13,
                    PowerId = Power.EARTHQUAKE_ID,
                    Value = 2
                },
                new CardPower
                {
                    Id = 15,
                    CardId = 14,
                    PowerId = Power.RANDOM_PAIN_ID,
                    Value = 0
                }
            ];
        }

        public static Card[] SeedCards()
        {
            return
            [
                new Card
                {
                    Id = 1,
                    Name = "Faust",
                    Attack = 3,
                    Health = 3,
                    Cost = 3,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Faust_Full.png"
                }, new Card
                {
                    Id = 2,
                    Name = "Ishmael",
                    Attack = 2,
                    Health = 5,
                    Cost = 3,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Ishmael_Full.png"
                }, new Card
                {
                    Id = 3,
                    Name = "Don Quixote",
                    Attack = 2,
                    Health = 1,
                    Cost = 1,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Don_Quixote_Full.png"
                }, new Card
                {
                    Id = 4,
                    Name = "Mersault",
                    Attack = 8,
                    Health = 4,
                    Cost = 4,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Meursault_Full.png"
                }, new Card
                {
                    Id = 105,
                    Name = "Hong Lu",
                    Attack = 7,
                    Health = 7,
                    Cost = 5,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Hong_Lu_Full.png"
                }, new Card
                {
                    Id = 106,
                    Name = "Heathcliff",
                    Attack = 4,
                    Health = 2,
                    Cost = 2,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Heathcliff_Full.png"
                }, new Card
                {
                    Id = 107,
                    Name = "Outis",
                    Attack = 6,
                    Health = 3,
                    Cost = 4,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Outis_Full.png"
                }, new Card
                {
                    Id = 108,
                    Name = "Gregor",
                    Attack = 1,
                    Health = 9,
                    Cost = 2,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Gregor_Full.png"
                }, new Card
                {
                    Id = 9,
                    Name = "Yi Sang",
                    Attack = 5,
                    Health = 1,
                    Cost = 2,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Yi_Sang_Full.png"
                }, new Card
                {
                    Id = 10,
                    Name = "Rodion",
                    Attack = 6,
                    Health = 1,
                    Cost = 2,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Rodion_Full.png"
                }, new Card
                {
                    Id = 11,
                    Name = "Ryōshū",
                    Attack = 6,
                    Health = 8,
                    Cost = 4,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Ry\u014Dsh\u016B_Full.png",
                }, new Card
                {
                    Id = 12,
                    Name = "Sinclair",
                    Attack = 4,
                    Health = 7,
                    Cost = 4,
                    ImageUrl = "https://limbuscompany.wiki.gg/images/LCB_Sinner_Sinclair_Full.png",
                }, new Card
                {
                    Id = 13,
                    Name = "Earthquake",
                    Attack = 0,
                    Health = 0,
                    Cost = 2,
                    ImageUrl = "/images/Earthquake.png",
                    IsSpell = true
                }, new Card
                {
                    Id = 14,
                    Name = "Random Pain",
                    Attack = 0,
                    Health = 0,
                    Cost = 2,
                    ImageUrl = "/images/RandomPain.png",
                    IsSpell = true
                }
            ];
        }

        public static IdentityUser[] SeedUsers()
        {
            PasswordHasher<IdentityUser> hasher = new();
            IdentityUser admin = new()
            {
                Id = "11111111-1111-1111-1111-111111111111",
                UserName = "admin@admin.com",
                Email = "admin@admin.com",
                // La comparaison d'identity se fait avec les versions normalisés
                NormalizedEmail = "ADMIN@ADMIN.COM",
                NormalizedUserName = "ADMIN@ADMIN.COM",
                EmailConfirmed = true,
                // On encrypte le mot de passe
                PasswordHash = hasher.HashPassword(null, "Passw0rd!"),
                LockoutEnabled = true
            };

            return [admin];
        }

        public static IdentityRole[] SeedRoles()
        {
            IdentityRole adminRole = new()
            {
                Id = "11111111-1111-1111-1111-111111111112",
                Name = ApplicationDbContext.ADMIN_ROLE,
                NormalizedName = ApplicationDbContext.ADMIN_ROLE.ToUpper()
            };

            return [adminRole];
        }

        public static IdentityUserRole<string>[] SeedUserRoles()
        {
            IdentityUserRole<string> userAdmin = new()
            {
                RoleId = "11111111-1111-1111-1111-111111111112",
                UserId = "11111111-1111-1111-1111-111111111111"
            };
            return [userAdmin];
        }

        public static IdentityUser[] SeedTestUsers()
        {
            return
            [
                new IdentityUser()
                {
                    Id = "User1Id"
                },
                new IdentityUser
                {
                Id = "User2Id"
                }
            ];
        }

        public static Player[] SeedTestPlayers()
        {
            return
            [
                new Player
                {
                    Id = 1,
                    Name = "Test player 1",
                    UserId = "User1Id"

                },
                new Player
                {
                    Id = 2,
                    Name = "Test player 2",
                    UserId = "User2Id"
                }
            ];
        }

        // Ajout du seed des cartes de départ
        public static StartingCard[] SeedStartingCards()
        {
            return 
            [
                new StartingCard
                {
                    Id = 1,
                    CardId = 1
                },
                new StartingCard
                {
                    Id = 2,
                    CardId = 2
                },
                new StartingCard
                {
                    Id = 3,
                    CardId = 3
                },
                new StartingCard
                {
                    Id = 4,
                    CardId = 4
                },
                new StartingCard
                {
                    Id = 5,
                    CardId = 4
                },
                new StartingCard
                {
                    Id = 6,
                    CardId = 105
                },
                new StartingCard
                {
                    Id = 7,
                    CardId = 105
                },
                new StartingCard
                {
                    Id = 8,
                    CardId = 106
                },
                new StartingCard
                {
                    Id = 9,
                    CardId = 106
                },
                new StartingCard
                {
                    Id = 10,
                    CardId = 13
                },
                new StartingCard
                {
                    Id = 11,
                    CardId = 14
                }
            ];
        }

        // Ajout du seed pour la configuration du jeu (GameConfig)
        public static GameConfig[] SeedGameConfigs()
        {
            return
            [
                new GameConfig
                {
                    Id = 1,
                    NbCardsToDraw = 4,
                    ManaByTurn = 3,
                    NbDecksMax = 3,
                    NbCardsMaxByDeck = 12
                }
            ];
        }
    }
}

