using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces.MarketData;

namespace TradePilot.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/market")]
public sealed class MarketController : ControllerBase
{
    private readonly IMockMarketDataService _market;

    public MarketController(IMockMarketDataService market) => _market = market;

    [HttpGet("overview")]
    public ActionResult<IReadOnlyCollection<MarketIndexResponse>> Overview([FromQuery] string market = "IN")
        => Ok(_market.GetOverview(market));

    [HttpGet("status")]
    public IActionResult Status([FromQuery] string market = "IN") => Ok(new
    {
        market,
        status = "Closed",
        dataSource = "TradePilot Mock Provider",
        dataMode = "Simulated",
        timestampUtc = DateTimeOffset.UtcNow
    });
}
