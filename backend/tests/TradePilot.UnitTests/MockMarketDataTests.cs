using TradePilot.Infrastructure.MarketData;

namespace TradePilot.UnitTests;

public sealed class MockMarketDataTests
{
    [Fact]
    public void IndiaOverview_IsClearlySimulated()
    {
        var service = new MockMarketDataService();

        var result = service.GetOverview("IN");

        Assert.NotEmpty(result);
        Assert.All(result, index =>
        {
            Assert.Equal("INR", index.Currency);
            Assert.Equal("Simulated", index.DataMode);
        });
    }

    [Fact]
    public void InstrumentSearch_FiltersBySymbolAndExchange()
    {
        var service = new MockMarketDataService();

        var result = service.Search("AAPL", "NASDAQ");

        var instrument = Assert.Single(result);
        Assert.Equal("AAPL", instrument.Symbol);
        Assert.Equal("NASDAQ", instrument.ExchangeCode);
    }

    [Fact]
    public void UnsupportedTimeframe_FallsBackToDaily()
    {
        var service = new MockMarketDataService();

        var result = service.GetHistory("RELIANCE", "NSE", "unsupported");

        Assert.Equal("1D", result.Timeframe);
        Assert.NotEmpty(result.Candles);
    }
}
