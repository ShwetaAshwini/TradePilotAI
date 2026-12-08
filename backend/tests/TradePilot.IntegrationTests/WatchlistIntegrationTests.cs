using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TradePilot.Application.DTOs;

namespace TradePilot.IntegrationTests;

public sealed class WatchlistIntegrationTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public WatchlistIntegrationTests(TestApiFactory factory) => _factory = factory;

    [Fact]
    public async Task AuthenticatedUser_CanAddAndRemoveInstrumentFromWatchlist()
    {
        using var client = _factory.CreateClient();
        var registration = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            email = $"watchlist-{Guid.NewGuid():N}@example.com",
            password = "TradePilot!234",
            displayName = "Watchlist Test"
        });

        Assert.True(registration.IsSuccessStatusCode, await registration.Content.ReadAsStringAsync());
        var auth = await registration.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        var instrumentsResponse = await client.GetAsync("/api/v1/instruments/search?query=RELIANCE&exchange=NSE");
        instrumentsResponse.EnsureSuccessStatusCode();
        var instruments = await instrumentsResponse.Content.ReadFromJsonAsync<InstrumentSearchResponse[]>();
        var instrument = Assert.Single(instruments!);

        var createResponse = await client.PostAsJsonAsync("/api/v1/watchlists", new { name = "Long term" });
        createResponse.EnsureSuccessStatusCode();
        var watchlist = await createResponse.Content.ReadFromJsonAsync<WatchlistResponse>();
        Assert.NotNull(watchlist);

        var addResponse = await client.PostAsJsonAsync(
            $"/api/v1/watchlists/{watchlist.Id}/items",
            new { instrumentId = instrument.Id });

        Assert.Equal(HttpStatusCode.OK, addResponse.StatusCode);
        var item = await addResponse.Content.ReadFromJsonAsync<WatchlistItemResponse>();
        Assert.NotNull(item);
        Assert.Equal(instrument.Id, item.InstrumentId);

        var deleteResponse = await client.DeleteAsync(
            $"/api/v1/watchlists/{watchlist.Id}/items/{item.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }
}
