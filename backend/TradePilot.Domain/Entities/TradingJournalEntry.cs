namespace TradePilot.Domain.Entities;

public sealed class TradingJournalEntry
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string Symbol { get; set; }
    public required string ExchangeCode { get; set; }
    public required string Direction { get; set; }
    public decimal EntryPrice { get; set; }
    public decimal? ExitPrice { get; set; }
    public decimal Quantity { get; set; }
    public decimal? StopLoss { get; set; }
    public decimal? TargetPrice { get; set; }
    public decimal? RealizedPnl { get; set; }
    public decimal? Fees { get; set; }
    public required string Status { get; set; }
    public string? Setup { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset TradeDateUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public ApplicationUser User { get; set; } = null!;
}
