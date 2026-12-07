namespace TradePilot.Application.DTOs;

/// <summary>Returns a clearly identified market index value.</summary>
public sealed record MarketIndexResponse(string Name, string Exchange, string Currency, decimal Value, decimal PercentageChange, string MarketStatus, string DataSource, string DataMode, DateTimeOffset DataTimestampUtc);

/// <summary>Returns a searchable market instrument.</summary>
public sealed record InstrumentSearchResponse(Guid Id, string Symbol, string Name, string ExchangeCode, string InstrumentType, string? Sector);

/// <summary>Returns a candle in a historical price series.</summary>
public sealed record PriceCandleResponse(DateTimeOffset TimestampUtc, decimal Open, decimal High, decimal Low, decimal Close, long Volume);

/// <summary>Returns a historical price series for an instrument.</summary>
public sealed record InstrumentHistoryResponse(string Symbol, string ExchangeCode, string Timeframe, string DataSource, string DataMode, IReadOnlyCollection<PriceCandleResponse> Candles);
