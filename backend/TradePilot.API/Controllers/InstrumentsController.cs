using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces.MarketData;

namespace TradePilot.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/instruments")]
public sealed class InstrumentsController : ControllerBase
{
    private readonly IMockMarketDataService _market;

    public InstrumentsController(IMockMarketDataService market) => _market = market;

    [HttpGet("search")]
    public ActionResult<IReadOnlyCollection<InstrumentSearchResponse>> Search([FromQuery] string? query, [FromQuery] string? exchange)
        => Ok(_market.Search(query, exchange));

    [HttpGet("{symbol}/history")]
    public ActionResult<InstrumentHistoryResponse> History(string symbol, [FromQuery] string exchange = "NSE", [FromQuery] string timeframe = "1D")
        => Ok(_market.GetHistory(symbol, exchange, timeframe));
}
