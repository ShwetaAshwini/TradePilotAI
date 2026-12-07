using TradePilot.Application.DTOs;
using TradePilot.Infrastructure.TechnicalAnalysis;

namespace TradePilot.UnitTests;

public sealed class TechnicalIndicatorTests
{
    [Fact]
    public void InsufficientCandles_ReturnsNullForSma50()
    {
        var service = new TechnicalIndicatorService();
        var candles = Enumerable.Range(1, 10).Select(i => new IndicatorCandle(100m + i, 105m + i, 95m + i, 1000)).ToArray();

        var result = service.Calculate(new TechnicalAnalysisRequest
        {
            Symbol = "RELIANCE",
            Exchange = "NSE",
            Candles = candles
        });

        Assert.Null(result.Indicators.Single(x => x.Name == "SMA 50").Value);
    }

    [Fact]
    public void PositiveKnownSeries_CalculatesSma20()
    {
        var service = new TechnicalIndicatorService();
        var candles = Enumerable.Range(1, 20).Select(i => new IndicatorCandle(i, i + 1, i - 1, 1000)).ToArray();

        var result = service.Calculate(new TechnicalAnalysisRequest
        {
            Symbol = "TEST",
            Exchange = "NSE",
            Candles = candles
        });

        Assert.Equal(10.5m, result.Indicators.Single(x => x.Name == "SMA 20").Value);
    }
}
