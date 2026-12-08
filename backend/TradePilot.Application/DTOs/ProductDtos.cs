namespace TradePilot.Application.DTOs;

public sealed record ScannerRequest
{
    public string Market { get; init; } = "IN";
    public string Trend { get; init; } = "ALL";
    public decimal? MinimumChangePercent { get; init; }
}

public sealed record ScannerResult(
    string Symbol,
    string Name,
    string ExchangeCode,
    decimal LastPrice,
    decimal ChangePercent,
    decimal Volume,
    string Sector,
    string Signal,
    string DataMode);

public sealed record AiBriefRequest
{
    public required string Message { get; init; }
    public string Symbol { get; init; } = "";
    public string Exchange { get; init; } = "";
}

public sealed record AiBriefResponse(
    string Reply,
    string RiskDisclosure,
    string DataMode,
    DateTimeOffset TimestampUtc);

public sealed record MarketNewsResponse(
    Guid Id,
    string Headline,
    string Summary,
    string Source,
    string Category,
    DateTimeOffset PublishedAtUtc,
    string DataMode);

