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

        var symbol = string.IsNullOrWhiteSpace(request.Symbol)
            ? "the selected market"
            : request.Symbol.Trim().ToUpperInvariant();
        var exchange = string.IsNullOrWhiteSpace(request.Exchange)
            ? string.Empty
            : $" ({request.Exchange.Trim().ToUpperInvariant()})";
        var subject = $"{symbol}{exchange}";
        var message = request.Message.Trim();

        var reply = message.Contains("risk", StringComparison.OrdinalIgnoreCase) ||
                    message.Contains("position size", StringComparison.OrdinalIgnoreCase) ||
                    message.Contains("stop loss", StringComparison.OrdinalIgnoreCase)
            ? $"Risk review — {subject}\n• Set a maximum planned loss before entering a position.\n• Educational position-size formula: risk amount ÷ absolute distance between entry and stop, before fees and slippage.\n• Also review liquidity, gap risk, and whether the stop reflects the point where your thesis is invalidated.\nNo account size, entry, stop, or target was provided, so no position size or trade signal is calculated."
            : message.Contains("rsi", StringComparison.OrdinalIgnoreCase) ||
              message.Contains("macd", StringComparison.OrdinalIgnoreCase) ||
              message.Contains("indicator", StringComparison.OrdinalIgnoreCase)
                ? $"Indicator guide — {subject}\n• RSI summarizes recent momentum; it does not predict a reversal by itself.\n• MACD compares moving averages and can lag in fast or sideways markets.\n• Compare indicator readings with the price trend, volume, timeframe, and data timestamp. Conflicting signals are a reason to investigate, not a standalone action."
                : message.Contains("market", StringComparison.OrdinalIgnoreCase) ||
                  message.Contains("price", StringComparison.OrdinalIgnoreCase) ||
                  message.Contains("trend", StringComparison.OrdinalIgnoreCase) ||
                  message.Contains("quote", StringComparison.OrdinalIgnoreCase)
                    ? $"Market context — {subject}\nThis educational demo cannot access current quotes or price history and cannot verify a live trend. Check Market Overview for the provider, data mode, and latest trading timestamp. No current price, forecast, or signal is generated here."
                    : message.Contains("checklist", StringComparison.OrdinalIgnoreCase) ||
                      message.Contains("setup", StringComparison.OrdinalIgnoreCase) ||
                      message.Contains("plan", StringComparison.OrdinalIgnoreCase)
                        ? $"Pre-trade checklist — {subject}\n• Write down the setup and what would invalidate it.\n• Define the maximum planned loss and calculate size from the entry-to-stop distance.\n• Check liquidity, fees, slippage, relevant events, and the intended exit.\n• Confirm the quote timestamp and data mode before interpreting any chart."
                        : $"Learning brief — {subject}\nI can help explain risk planning, position sizing, RSI/MACD, market-data freshness, or a pre-trade checklist. Include the details you want explained; this demo does not read your portfolio or calculate a personalized trade.";

        return new AiBriefResponse(
            reply,
            "Educational information only; not personalized financial advice. This is a simulated rules-based demo, not a connected AI model.",
            "Simulated rules-based educational template",
            DateTimeOffset.UtcNow);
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
