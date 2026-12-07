namespace TradePilot.Domain.Entities;

public sealed class PortfolioTransaction
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string Symbol { get; set; }
    public required string ExchangeCode { get; set; }
    public required string TransactionType { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Fees { get; set; }
    public DateTimeOffset TransactionDateUtc { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public bool IsDeleted { get; set; }
    public ApplicationUser User { get; set; } = null!;
}
