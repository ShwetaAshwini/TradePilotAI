using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/instruments/{symbol}/indicators")]
public sealed class TechnicalAnalysisController : ControllerBase
{
    private readonly ITechnicalIndicatorService _indicators;

    public TechnicalAnalysisController(ITechnicalIndicatorService indicators) => _indicators = indicators;

    [HttpPost]
    public ActionResult<TechnicalAnalysisResponse> Calculate(string symbol, [FromBody] TechnicalAnalysisRequest request)
    {
        var normalized = request with { Symbol = symbol, Exchange = request.Exchange }; 
        return Ok(_indicators.Calculate(normalized));
    }
}
