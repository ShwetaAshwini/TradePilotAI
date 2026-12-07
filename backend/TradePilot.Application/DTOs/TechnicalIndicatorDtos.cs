namespace TradePilot.Application.DTOs;

/// <summary>Represents a single market price candle used by indicator calculations.</summary>
public sealed record IndicatorCandle(decimal Close, decimal High, decimal Low, long Volume);

/// <summary>Represents the structured result of one technical indicator.</summary>
public sealed record IndicatorResult(string Name, decimal? Value, decimal? SecondaryValue, string Timeframe, string Interpretation, DateTimeOffset CalculationTimestampUtc, DateTimeOffset? SourceTimestampUtc);

/// <summary>Requests a technical analysis calculation over supplied candles.</summary>
public sealed record TechnicalAnalysisRequest
{
    public required string Symbol { get; init; }
    public required string Exchange { get; init; }
    public string Timeframe { get; init; } = "1D";
    public required IReadOnlyCollection<IndicatorCandle> Candles { get; init; }
}

/// <summary>Returns technical indicator values and educational interpretations.</summary>
public sealed record TechnicalAnalysisResponse(string Symbol, string Exchange, string Timeframe, string DataSource, string DataMode, DateTimeOffset CalculationTimestampUtc, IReadOnlyCollection<IndicatorResult> Indicators);
