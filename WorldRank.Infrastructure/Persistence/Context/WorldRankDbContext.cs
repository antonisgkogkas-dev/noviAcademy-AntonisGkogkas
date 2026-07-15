using System;
using Microsoft.EntityFrameworkCore;
using WorldRank.Domain.Entities;

namespace WorldRank.Infrastructure.Persistence.Context;

public partial class WorldRankDbContext : DbContext
{
    public DbSet<Player> Players { get; set; }
    public DbSet<Wallet> Wallets { get; set; }

    public WorldRankDbContext(DbContextOptions<WorldRankDbContext> options) : base(options)
    {
    }

    public DbSet<CurrencyRates> CurrencyRates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Player>(x =>
        {
            x.ToTable("Players");
            x.HasKey(p => p.Id);
            x.Property(p => p.Id).ValueGeneratedNever();
            x.Property(p => p.Name).IsRequired();
            x.Property(p => p.Score).IsRequired();
        });

        modelBuilder.Entity<Wallet>(x =>
        {
            x.ToTable("Wallets");
            x.HasKey(w => w.Id);
            x.Property(w => w.Id).ValueGeneratedOnAdd();
            x.Property(w => w.Balance).HasColumnType("decimal(18,2)").IsRequired();
            x.Property(w => w.IsBlocked).IsRequired();
            x.HasIndex(w => new { w.PlayerId, w.Currency }).IsUnique();
            x.HasOne<Player>()
             .WithMany() 
             .HasForeignKey(w => w.PlayerId)
             .OnDelete(DeleteBehavior.Cascade); 
        });
    }
}
