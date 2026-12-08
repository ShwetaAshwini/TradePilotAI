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
    private readonly IMarketDataService _market;

    public InstrumentsController(IMarketDataService market) => _market = market;

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyCollection<InstrumentSearchResponse>>> Search(
        [FromQuery] string? query,
        [FromQuery] string? exchange,
        CancellationToken cancellationToken)
        => Ok(await _market.SearchAsync(query, exchange, cancellationToken));

    [HttpGet("{symbol}/history")]
    public async Task<ActionResult<InstrumentHistoryResponse>> History(
        string symbol,
        [FromQuery] string exchange = "NSE",
        [FromQuery] string timeframe = "1D",
        CancellationToken cancellationToken = default)
        => Ok(await _market.GetHistoryAsync(symbol, exchange, timeframe, cancellationToken));

    [HttpGet("{symbol}/quote")]
    public async Task<ActionResult<InstrumentQuoteResponse>> Quote(
        string symbol,
        [FromQuery] string exchange = "NSE",
        CancellationToken cancellationToken = default)
        => Ok(await _market.GetQuoteAsync(symbol, exchange, cancellationToken));
}
