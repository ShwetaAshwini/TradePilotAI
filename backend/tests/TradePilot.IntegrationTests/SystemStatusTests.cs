using Microsoft.AspNetCore.Mvc.Testing;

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
}
