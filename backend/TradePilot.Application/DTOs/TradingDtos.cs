namespace TradePilot.Application.DTOs;

public sealed record CreateJournalEntryRequest
{
    public required string Symbol { get; init; }
    public string ExchangeCode { get; init; } = "NSE";
    public required string Direction { get; init; }
    public decimal EntryPrice { get; init; }
    public decimal? ExitPrice { get; init; }
    public decimal Quantity { get; init; }
    public decimal? StopLoss { get; init; }
    public decimal? TargetPrice { get; init; }
    public decimal? Fees { get; init; }
    public string Status { get; init; } = "OPEN";
    public string? Setup { get; init; }
    public string? Notes { get; init; }
    public DateTimeOffset TradeDateUtc { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record UpdateJournalEntryRequest
{
    public required string Symbol { get; init; }
    public string ExchangeCode { get; init; } = "NSE";
    public required string Direction { get; init; }
    public decimal EntryPrice { get; init; }
    public decimal? ExitPrice { get; init; }
    public decimal Quantity { get; init; }
    public decimal? StopLoss { get; init; }
    public decimal? TargetPrice { get; init; }
    public decimal? Fees { get; init; }
    public string Status { get; init; } = "OPEN";
    public string? Setup { get; init; }
    public string? Notes { get; init; }
    public DateTimeOffset TradeDateUtc { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record TradingJournalEntryResponse(
    Guid Id,
    string Symbol,
    string ExchangeCode,
    string Direction,
    decimal EntryPrice,
    decimal? ExitPrice,
    decimal Quantity,
    decimal? StopLoss,
    decimal? TargetPrice,
    decimal? RealizedPnl,
    decimal? Fees,
    string Status,
    string? Setup,
    string? Notes,
    DateTimeOffset TradeDateUtc,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc);

public sealed record CreatePortfolioTransactionRequest
{
    public required string Symbol { get; init; }
    public string ExchangeCode { get; init; } = "NSE";
    public required string TransactionType { get; init; }
    public decimal Quantity { get; init; }
    public decimal Price { get; init; }
    public decimal Fees { get; init; }
    public DateTimeOffset TransactionDateUtc { get; init; } = DateTimeOffset.UtcNow;
    public string? Notes { get; init; }
}

public sealed record PortfolioTransactionResponse(
    Guid Id,
    string Symbol,
    string ExchangeCode,
    string TransactionType,
    decimal Quantity,
    decimal Price,
    decimal Fees,
    DateTimeOffset TransactionDateUtc,
    string? Notes,
    DateTimeOffset CreatedAtUtc);

public sealed record PortfolioHoldingResponse(
    string Symbol,
    string ExchangeCode,
    decimal Quantity,
    decimal AverageCost,
    decimal InvestedValue,
    decimal RealizedPnl,
    decimal Fees);
