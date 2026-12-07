namespace TradePilot.Domain.Entities;

public sealed class WatchlistItem
{
    public Guid Id { get; set; }
    public Guid WatchlistId { get; set; }
    public Guid InstrumentId { get; set; }
    public DateTimeOffset AddedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Watchlist Watchlist { get; set; } = null!;
    public Instrument Instrument { get; set; } = null!;
}
