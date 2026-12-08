using TradePilot.Infrastructure.MarketData;

namespace TradePilot.UnitTests;

public sealed class MockMarketDataTests
{
    [Fact]
    public async Task IndiaOverview_IsClearlySimulated()
    {
        var service = new MockMarketDataService();

        var result = await service.GetOverviewAsync("IN");

        Assert.NotEmpty(result);
        Assert.All(result, index =>
        {
            Assert.Equal("INR", index.Currency);
            Assert.Equal("Simulated", index.DataMode);
        });
    }

    [Fact]
    public async Task InstrumentSearch_FiltersBySymbolAndExchange()
    {
        var service = new MockMarketDataService();

        var result = await service.SearchAsync("AAPL", "NASDAQ");

        var instrument = Assert.Single(result);
        Assert.Equal("AAPL", instrument.Symbol);
        Assert.Equal("NASDAQ", instrument.ExchangeCode);
    }

    [Fact]
    public async Task UnsupportedTimeframe_FallsBackToDaily()
    {
        var service = new MockMarketDataService();

        var result = await service.GetHistoryAsync("RELIANCE", "NSE", "unsupported");

        Assert.Equal("1D", result.Timeframe);
        Assert.NotEmpty(result.Candles);
    }
}
