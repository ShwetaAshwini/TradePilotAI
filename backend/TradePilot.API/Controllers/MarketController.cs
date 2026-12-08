using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces.MarketData;
using TradePilot.Infrastructure.ExternalServices;

namespace TradePilot.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/market")]
public sealed class MarketController : ControllerBase
{
    private readonly IMarketDataService _market;
    private readonly IDataProviderStatus _provider;

    public MarketController(IMarketDataService market, IDataProviderStatus provider)
    {
        _market = market;
        _provider = provider;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<IReadOnlyCollection<MarketIndexResponse>>> Overview(
        [FromQuery] string market = "IN",
        CancellationToken cancellationToken = default)
        => Ok(await _market.GetOverviewAsync(market, cancellationToken));

    [HttpGet("status")]
    public IActionResult Status([FromQuery] string market = "IN") => Ok(new
    {
        market,
        status = "See provider timestamps for current market data",
        dataSource = _provider.ProviderName,
        dataMode = _provider.DataMode,
        isAvailable = _provider.IsAvailable,
        timestampUtc = DateTimeOffset.UtcNow
    });
}
