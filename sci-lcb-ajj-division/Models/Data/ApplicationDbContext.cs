using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Models.Models;

namespace Models.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public const string ADMIN_ROLE = "admin";

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Card>().HasData(Seed.SeedCards());
        builder.Entity<Power>().HasData(Seed.SeedPowers());
        builder.Entity<Status>().HasData(Seed.SeedStatuses());
        builder.Entity<CardPower>().HasData(Seed.SeedCardPowers());

        builder.Entity<DeckCard>()
            .HasIndex(dc => new { dc.DeckId, dc.OwnedCardId })
            .IsUnique();

        builder.Entity<IdentityUser>().HasData(Seed.SeedUsers());
        builder.Entity<IdentityRole>().HasData(Seed.SeedRoles());
        builder.Entity<IdentityUserRole<string>>().HasData(Seed.SeedUserRoles());

        builder.Entity<IdentityUser>().HasData(Seed.SeedTestUsers());
        builder.Entity<Player>().HasData(Seed.SeedTestPlayers());

        // Ajouter le seed créé pour les cartes de départ dans la base de données
        builder.Entity<StartingCard>().HasData(Seed.SeedStartingCards());
        // Ajouter le seed créé pour la configuration du jeu dans la base de données
        builder.Entity<GameConfig>().HasData(Seed.SeedGameConfigs());
        // Lorsque le modèle de données se complexifient, il faut éventuellement utiliser Fluent API
        // https://learn.microsoft.com/en-us/ef/ef6/modeling/code-first/fluent/types-and-properties
        // pour préciser certaines relations.
        // Nous allons couvrir ce sujet plus tard dans la session
        builder.Entity<Match>()
            .HasOne(m => m.PlayerDataA)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<Match>()
            .HasOne(m => m.PlayerDataB)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PlayableCard>()
            .HasOne(pc => pc.CardsPileOwner)
            .WithMany(mp => mp.CardsPile)
            .HasForeignKey(pc => pc.CardsPileOwnerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<OwnedCard>()
            .HasOne(oc => oc.Player)
            .WithMany(p => p.OwnedCards)
            .HasForeignKey(oc => oc.PlayerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PlayableCard>()
            .HasOne(pc => pc.HandOwner)
            .WithMany(mp => mp.Hand)
            .HasForeignKey(pc => pc.HandOwnerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PlayableCard>()
            .HasOne(pc => pc.BattleFieldOwner)
            .WithMany(mp => mp.BattleField)
            .HasForeignKey(pc => pc.BattleFieldOwnerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PlayableCard>()
            .HasOne(pc => pc.GraveyardOwner)
            .WithMany(mp => mp.Graveyard)
            .HasForeignKey(pc => pc.GraveyardOwnerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PlayableCardStatus>()
            .HasOne(pcs => pcs.PlayableCard)
            .WithMany(pc => pc.Statuses)
            .HasForeignKey(pcs => pcs.PlayableCardId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PlayableCardStatus>()
            .HasOne(pcs => pcs.Status)
            .WithMany(s => s.PlayableCardStatuses)
            .HasForeignKey(pcs => pcs.StatusId)
            .OnDelete(DeleteBehavior.NoAction);
        // Fin de Fluent API
    }

    public DbSet<Card> Cards { get; set; } = default!;

    public DbSet<OwnedCard> OwnedCards { get; set; } = default!;

    public DbSet<Player> Players { get; set; } = default!;

    public DbSet<Match> Matches { get; set; } = default!;

    public DbSet<MatchPlayerData> MatchPlayersData { get; set; } = default!;

    public DbSet<StartingCard> StartingCards { get; set; } = default!;

    public DbSet<GameConfig> GameConfigs { get; set; } = default!;

    public DbSet<Deck> Decks { get; set; } = default!;

    public DbSet<DeckCard> DeckCards { get; set; } = default!;

    public DbSet<Status> Statuses { get; set; } = default!;
}
