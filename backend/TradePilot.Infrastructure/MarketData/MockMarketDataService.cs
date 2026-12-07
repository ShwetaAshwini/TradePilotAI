using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces.MarketData;

namespace TradePilot.Infrastructure.MarketData;

public sealed class MockMarketDataService : IMockMarketDataService
{
    private static readonly Guid RelianceId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid InfosysId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    private static readonly Guid HdfcId = Guid.Parse("10000000-0000-0000-0000-000000000003");
    private static readonly Guid AppleId = Guid.Parse("10000000-0000-0000-0000-000000000004");

    public IReadOnlyCollection<MarketIndexResponse> GetOverview(string market)
    {
        var now = DateTimeOffset.UtcNow;
        if (market.Equals("US", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                new("S&P 500", "NYSE", "USD", 6034.91m, 0.38m, "Closed", "TradePilot Mock Provider", "Simulated", now),
                new("NASDAQ Composite", "NASDAQ", "USD", 19514.40m, 0.52m, "Closed", "TradePilot Mock Provider", "Simulated", now),
                new("DOW JONES", "NYSE", "USD", 44772.88m, -0.14m, "Closed", "TradePilot Mock Provider", "Simulated", now),
                new("NASDAQ 100", "NASDAQ", "USD", 21012.03m, 0.61m, "Closed", "TradePilot Mock Provider", "Simulated", now)
            ];
        }

        return
        [
            new("NIFTY 50", "NSE", "INR", 24460.30m, 0.42m, "Closed", "TradePilot Mock Provider", "Simulated", now),
            new("NIFTY BANK", "NSE", "INR", 52321.15m, -0.12m, "Closed", "TradePilot Mock Provider", "Simulated", now),
            new("SENSEX", "BSE", "INR", 80544.44m, 0.38m, "Closed", "TradePilot Mock Provider", "Simulated", now),
            new("NIFTY IT", "NSE", "INR", 37814.20m, 0.67m, "Closed", "TradePilot Mock Provider", "Simulated", now)
        ];
    }

    public IReadOnlyCollection<InstrumentSearchResponse> Search(string? query, string? exchange)
    {
        var instruments = new InstrumentSearchResponse[]
        {
            new(RelianceId, "RELIANCE", "Reliance Industries", "NSE", "Equity", "Energy"),
            new(InfosysId, "INFY", "Infosys", "NSE", "Equity", "Information Technology"),
            new(HdfcId, "HDFCBANK", "HDFC Bank", "NSE", "Equity", "Financial Services"),
            new(AppleId, "AAPL", "Apple Inc.", "NASDAQ", "Equity", "Information Technology")
        };

        var result = instruments.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(exchange))
            result = result.Where(x => x.ExchangeCode.Equals(exchange, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(query))
            result = result.Where(x => x.Symbol.Contains(query, StringComparison.OrdinalIgnoreCase) || x.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
        return result.ToArray();
    }

    public InstrumentHistoryResponse GetHistory(string symbol, string exchange, string timeframe)
    {
        var normalizedTimeframe = timeframe switch { "1m" or "5m" or "15m" or "30m" or "1h" or "1D" or "1W" or "1M" => timeframe, _ => "1D" };
        var now = DateTimeOffset.UtcNow;
        var candles = new PriceCandleResponse[]
        {
            new(now.AddDays(-6), 23880m, 24010m, 23820m, 23970m, 11800000),
            new(now.AddDays(-5), 23970m, 24220m, 23910m, 24140m, 13200000),
            new(now.AddDays(-4), 24140m, 24280m, 24040m, 24210m, 12700000),
            new(now.AddDays(-3), 24210m, 24360m, 24160m, 24320m, 14100000),
            new(now.AddDays(-2), 24320m, 24430m, 24220m, 24390m, 13600000),
            new(now.AddDays(-1), 24390m, 24510m, 24310m, 24460m, 14900000),
            new(now, 24460m, 24540m, 24380m, 24520m, 9800000)
        };
        return new InstrumentHistoryResponse(symbol.ToUpperInvariant(), exchange.ToUpperInvariant(), normalizedTimeframe, "TradePilot Mock Provider", "Simulated", candles);
    }
}
