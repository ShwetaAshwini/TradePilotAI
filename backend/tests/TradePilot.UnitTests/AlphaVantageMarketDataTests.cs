using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using TradePilot.Infrastructure.Configuration;
using TradePilot.Infrastructure.ExternalServices;
using TradePilot.Infrastructure.MarketData;

namespace TradePilot.UnitTests;

public sealed class AlphaVantageMarketDataTests
{
    [Fact]
    public async Task GetQuote_ParsesProviderValuesAndUsesSelectedEntitlement()
    {
        var handler = new StubHandler("""
            {
              "Global Quote": {
                "01. symbol": "IBM",
                "02. open": "280.0000",
                "03. high": "282.0000",
                "04. low": "278.0000",
                "05. price": "281.2500",
                "06. volume": "1000",
                "07. latest trading day": "2026-12-07",
                "08. previous close": "279.0000",
                "09. change": "2.2500",
                "10. change percent": "0.8065%"
              }
            }
            """);
        var service = CreateService(handler, "realtime");

        var quote = await service.GetQuoteAsync("IBM", "NYSE");

        Assert.Equal(281.25m, quote.Price);
        Assert.Equal(0.8065m, quote.ChangePercent);
        Assert.Equal(new DateOnly(2026, 12, 7), quote.LatestTradingDay);
        Assert.Contains("Real-time", quote.DataMode);
        Assert.Contains("entitlement=realtime", handler.RequestUri!.Query);
    }

    [Fact]
    public async Task GetHistory_ParsesAndOrdersDailyCandles()
    {
        var handler = new StubHandler("""
            {
              "Meta Data": {},
              "Time Series (Daily)": {
                "2026-12-07": {
                  "1. open": "10", "2. high": "12", "3. low": "9",
                  "4. close": "11", "5. volume": "100"
                },
                "2026-12-04": {
                  "1. open": "8", "2. high": "10", "3. low": "7",
                  "4. close": "9", "5. volume": "80"
                }
              }
            }
            """);
        var service = CreateService(handler);

        var history = await service.GetHistoryAsync("AAPL", "NASDAQ", "1D");

        Assert.Equal(2, history.Candles.Count);
        Assert.Equal(9m, history.Candles.First().Close);
        Assert.Contains("not live", history.DataMode);
        Assert.DoesNotContain("entitlement=", handler.RequestUri!.Query);
    }

    [Fact]
    public async Task GetQuote_WithoutConfiguredKeyFailsExplicitly()
    {
        var handler = new StubHandler("{}");
        var service = new AlphaVantageMarketDataService(
            new HttpClient(handler),
            Options.Create(new AlphaVantageOptions()));

        var error = await Assert.ThrowsAsync<MarketDataProviderException>(
            () => service.GetQuoteAsync("AAPL", "NASDAQ"));

        Assert.Contains("AlphaVantage__ApiKey", error.Message);
        Assert.Null(handler.RequestUri);
    }

    [Fact]
    public async Task ProviderRateLimitMessageIsSurfaced()
    {
        var handler = new StubHandler("""{"Note":"Provider request limit reached."}""");
        var service = CreateService(handler);

        var error = await Assert.ThrowsAsync<MarketDataProviderException>(
            () => service.GetQuoteAsync("AAPL", "NASDAQ"));

        Assert.Equal("Provider request limit reached.", error.Message);
    }

    private static AlphaVantageMarketDataService CreateService(StubHandler handler, string entitlement = "delayed")
        => new(
            new HttpClient(handler),
            Options.Create(new AlphaVantageOptions
            {
                ApiKey = "unit-test-key",
                IntradayEntitlement = entitlement
            }));

    private sealed class StubHandler(string responseBody) : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            });
        }
    }
}
