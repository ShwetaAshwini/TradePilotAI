using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.Infrastructure.Services;

public sealed class MockProductService : IProductService
{
    public IReadOnlyCollection<ScannerResult> Scan(ScannerRequest request)
    {
        var marketUs = request.Market.Equals("US", StringComparison.OrdinalIgnoreCase);
        ScannerResult[] results =
        [
            new("RELIANCE", "Reliance Industries", "NSE", 3128.10m, 1.42m, 18_500_000m, "Energy", "BULLISH", "Simulated"),
            new("INFY", "Infosys", "NSE", 1842.40m, 2.10m, 12_200_000m, "Information Technology", "BULLISH", "Simulated"),
            new("HDFCBANK", "HDFC Bank", "NSE", 1912.65m, -0.38m, 9_800_000m, "Financial Services", "NEUTRAL", "Simulated"),
            new("AAPL", "Apple Inc.", "NASDAQ", 246.30m, 0.82m, 42_100_000m, "Technology", "BULLISH", "Simulated"),
        ];
        if (marketUs) results = results.Where(x => x.ExchangeCode == "NASDAQ").ToArray();
        else results = results.Where(x => x.ExchangeCode is "NSE" or "BSE").ToArray();
        if (request.Trend.Equals("BULLISH", StringComparison.OrdinalIgnoreCase))
            results = results.Where(x => x.Signal == "BULLISH").ToArray();
        if (request.Trend.Equals("BEARISH", StringComparison.OrdinalIgnoreCase))
            results = results.Where(x => x.Signal == "BEARISH").ToArray();
        if (request.MinimumChangePercent.HasValue)
            results = results.Where(x => Math.Abs(x.ChangePercent) >= request.MinimumChangePercent.Value).ToArray();
        return results;
    }

    public AiBriefResponse CreateAiBrief(AiBriefRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            throw new ArgumentException("Message is required.");
        var symbol = string.IsNullOrWhiteSpace(request.Symbol) ? "the selected market" : request.Symbol.Trim().ToUpperInvariant();
        var reply = $"For {symbol}, the structured mock analysis suggests monitoring trend, support/resistance, volume and risk/reward before any decision. This is educational context, not a trade recommendation.";
        return new AiBriefResponse(reply, "No financial advice. Simulated educational output only.", "Simulated", DateTimeOffset.UtcNow);
    }

    public IReadOnlyCollection<MarketNewsResponse> GetNews(string market)
    {
        var now = DateTimeOffset.UtcNow;
        return
        [
            new(Guid.NewGuid(), "Technology stocks lead market momentum", "Sector participation remains constructive while traders watch key resistance levels.", "TradePilot Simulated Feed", "Markets", now.AddMinutes(-20), "Simulated"),
            new(Guid.NewGuid(), "Banking sector volatility remains elevated", "Interest-rate sensitivity continues to influence intraday moves across financial stocks.", "TradePilot Simulated Feed", "Sector", now.AddHours(-1), "Simulated"),
            new(Guid.NewGuid(), "Risk discipline remains essential", "Position sizing and stop-loss planning remain the primary controls for uncertain sessions.", "TradePilot Simulated Feed", "Education", now.AddHours(-3), "Simulated")
        ];
    }
}
