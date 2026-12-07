using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.Infrastructure.TechnicalAnalysis;

public sealed class TechnicalIndicatorService : ITechnicalIndicatorService
{
    public TechnicalAnalysisResponse Calculate(TechnicalAnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Symbol)) throw new ArgumentException("Symbol is required.");
        if (request.Candles.Count == 0) throw new ArgumentException("At least one valid candle is required.");

        var closes = request.Candles.Select(x => x.Close).Where(x => x > 0).ToArray();
        if (closes.Length == 0) throw new ArgumentException("Candles must contain positive close prices.");

        var now = DateTimeOffset.UtcNow;
        var sma20 = SimpleAverage(closes, 20);
        var sma50 = SimpleAverage(closes, 50);
        var ema9 = ExponentialAverage(closes, 9);
        var ema20 = ExponentialAverage(closes, 20);
        var rsi = RelativeStrengthIndex(closes, 14);
        var (middle, upper, lower) = BollingerBands(closes, 20, 2m);

        var indicators = new List<IndicatorResult>
        {
            Create("SMA 20", sma20, null, request.Timeframe, closes.Length >= 20 ? "Trend reference calculated from 20 closes" : "Insufficient data; fewer than 20 closes", now),
            Create("SMA 50", sma50, null, request.Timeframe, closes.Length >= 50 ? "Trend reference calculated from 50 closes" : "Insufficient data; fewer than 50 closes", now),
            Create("EMA 9", ema9, null, request.Timeframe, "Short-term momentum reference", now),
            Create("EMA 20", ema20, null, request.Timeframe, "Medium-term momentum reference", now),
            Create("RSI 14", rsi, null, request.Timeframe, rsi is null ? "Insufficient data; requires 15 closes" : rsi >= 70 ? "Overbought range (educational interpretation)" : rsi <= 30 ? "Oversold range (educational interpretation)" : "Neutral momentum range", now),
            Create("Bollinger Middle", middle, null, request.Timeframe, "20-period mean", now),
            Create("Bollinger Upper", upper, null, request.Timeframe, "Two standard deviations above mean", now),
            Create("Bollinger Lower", lower, null, request.Timeframe, "Two standard deviations below mean", now)
        };

        return new TechnicalAnalysisResponse(request.Symbol.ToUpperInvariant(), request.Exchange.ToUpperInvariant(), request.Timeframe, "TradePilot Calculated Service", "Simulated if mock candles are used", now, indicators);
    }

    private static IndicatorResult Create(string name, decimal? value, decimal? secondary, string timeframe, string interpretation, DateTimeOffset timestamp)
        => new(name, value, secondary, timeframe, interpretation, timestamp, timestamp);

    private static decimal? SimpleAverage(IReadOnlyList<decimal> values, int period)
    {
        if (values.Count < period) return null;
        return values.Skip(values.Count - period).Take(period).Average();
    }

    private static decimal? ExponentialAverage(IReadOnlyList<decimal> values, int period)
    {
        if (values.Count == 0) return null;
        var multiplier = 2m / (period + 1m);
        decimal ema = values.Take(Math.Min(period, values.Count)).Average();
        foreach (var value in values.Skip(Math.Min(period, values.Count))) ema = ((value - ema) * multiplier) + ema;
        return ema;
    }

    private static decimal? RelativeStrengthIndex(IReadOnlyList<decimal> values, int period)
    {
        if (values.Count <= period) return null;
        decimal gains = 0m;
        decimal losses = 0m;
        for (var i = values.Count - period; i < values.Count; i++)
        {
            var change = values[i] - values[i - 1];
            if (change >= 0) gains += change; else losses += Math.Abs(change);
        }
        if (losses == 0) return 100m;
        var relativeStrength = gains / losses;
        return 100m - (100m / (1m + relativeStrength));
    }

    private static (decimal? Middle, decimal? Upper, decimal? Lower) BollingerBands(IReadOnlyList<decimal> values, int period, decimal multiplier)
    {
        if (values.Count < period) return (null, null, null);
        var window = values.Skip(values.Count - period).Take(period).ToArray();
        var mean = window.Average();
        var variance = window.Average(value => (value - mean) * (value - mean));
        var standardDeviation = (decimal)Math.Sqrt((double)variance);
        return (mean, mean + (multiplier * standardDeviation), mean - (multiplier * standardDeviation));
    }
}
