using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradePilot.Domain.Entities;

namespace TradePilot.Infrastructure.Persistence;

public sealed class TradePilotDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public TradePilotDbContext(DbContextOptions<TradePilotDbContext> options) : base(options) { }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Exchange> Exchanges => Set<Exchange>();
    public DbSet<Instrument> Instruments => Set<Instrument>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();
    public DbSet<TradingJournalEntry> TradingJournalEntries => Set<TradingJournalEntry>();
    public DbSet<PortfolioTransaction> PortfolioTransactions => Set<PortfolioTransaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.DisplayName).HasMaxLength(100);
            entity.Property(x => x.Timezone).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.Email);
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Exchange>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.CountryCode).HasMaxLength(2).IsRequired();
            entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            entity.Property(x => x.TimeZoneId).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasData(InstrumentCatalogSeed.Exchanges);
        });

        builder.Entity<Instrument>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Symbol).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.InstrumentType).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Sector).HasMaxLength(100);
            entity.HasIndex(x => new { x.ExchangeId, x.Symbol }).IsUnique();
            entity.HasIndex(x => x.Name);
            entity.HasOne(x => x.Exchange).WithMany(x => x.Instruments).HasForeignKey(x => x.ExchangeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasData(InstrumentCatalogSeed.Instruments);
        });

        builder.Entity<Watchlist>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => new { x.UserId, x.Name });
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<WatchlistItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.WatchlistId, x.InstrumentId }).IsUnique();
            entity.HasOne(x => x.Watchlist).WithMany(x => x.Items).HasForeignKey(x => x.WatchlistId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Instrument).WithMany().HasForeignKey(x => x.InstrumentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<TradingJournalEntry>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Symbol).HasMaxLength(30).IsRequired();
            entity.Property(x => x.ExchangeCode).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Direction).HasMaxLength(10).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Setup).HasMaxLength(200);
            entity.Property(x => x.Notes).HasMaxLength(4000);
            entity.Property(x => x.EntryPrice).HasPrecision(18, 6);
            entity.Property(x => x.ExitPrice).HasPrecision(18, 6);
            entity.Property(x => x.Quantity).HasPrecision(18, 6);
            entity.Property(x => x.StopLoss).HasPrecision(18, 6);
            entity.Property(x => x.TargetPrice).HasPrecision(18, 6);
            entity.Property(x => x.RealizedPnl).HasPrecision(18, 6);
            entity.Property(x => x.Fees).HasPrecision(18, 6);
            entity.HasIndex(x => new { x.UserId, x.TradeDateUtc });
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<PortfolioTransaction>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Symbol).HasMaxLength(30).IsRequired();
            entity.Property(x => x.ExchangeCode).HasMaxLength(20).IsRequired();
            entity.Property(x => x.TransactionType).HasMaxLength(10).IsRequired();
            entity.Property(x => x.Quantity).HasPrecision(18, 6);
            entity.Property(x => x.Price).HasPrecision(18, 6);
            entity.Property(x => x.Fees).HasPrecision(18, 6);
            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.HasIndex(x => new { x.UserId, x.TransactionDateUtc });
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
