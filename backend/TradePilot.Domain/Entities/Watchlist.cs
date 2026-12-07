namespace TradePilot.Domain.Entities;

public sealed class Watchlist
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string Name { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public ApplicationUser User { get; set; } = null!;
    public ICollection<WatchlistItem> Items { get; set; } = [];
}
