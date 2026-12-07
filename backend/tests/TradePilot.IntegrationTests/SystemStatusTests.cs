using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;

namespace TradePilot.IntegrationTests;

public sealed class SystemStatusTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SystemStatusTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task SystemStatus_ReturnsSimulatedProvider()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/system/status");

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Simulated", body);
        Assert.Contains("TradePilot Mock Provider", body);
    }

    [Fact]
    public async Task MarketEndpoints_ReturnSimulatedData()
    {
        using var client = _factory.CreateClient();

        var overview = await client.GetAsync("/api/v1/market/overview?market=IN");
        var search = await client.GetAsync("/api/v1/instruments/search?query=RELIANCE&exchange=NSE");

        overview.EnsureSuccessStatusCode();
        search.EnsureSuccessStatusCode();
        Assert.Contains("Simulated", await overview.Content.ReadAsStringAsync());
        Assert.Contains("RELIANCE", await search.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task TradingJournalAndPortfolioRequireAuthentication()
    {
        using var client = _factory.CreateClient();

        var journal = await client.GetAsync("/api/v1/journal");
        var portfolio = await client.GetAsync("/api/v1/portfolio/holdings");

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, journal.StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, portfolio.StatusCode);
    }

    [Fact]
    public async Task ProductEndpoints_ReturnStructuredMockData()
    {
        using var client = _factory.CreateClient();

        var scan = await client.PostAsJsonAsync("/api/v1/scanner", new { market = "IN", trend = "ALL", minimumChangePercent = 0 });
        var ai = await client.PostAsJsonAsync("/api/v1/ai/brief", new { message = "Review this setup", symbol = "RELIANCE" });
        var news = await client.GetAsync("/api/v1/news?market=IN");

        scan.EnsureSuccessStatusCode();
        ai.EnsureSuccessStatusCode();
        news.EnsureSuccessStatusCode();
        Assert.Contains("RELIANCE", await scan.Content.ReadAsStringAsync());
        Assert.Contains("Simulated", await ai.Content.ReadAsStringAsync());
        Assert.Contains("TradePilot Simulated Feed", await news.Content.ReadAsStringAsync());
    }
}
