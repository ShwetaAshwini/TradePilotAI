using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/risk")]
public sealed class RiskController : ControllerBase
{
    private readonly IRiskCalculationService _risk;

    public RiskController(IRiskCalculationService risk) => _risk = risk;

    [HttpPost("calculate")]
    public ActionResult<RiskCalculationResponse> Calculate(RiskCalculationRequest request)
        => Ok(_risk.Calculate(request));
}
