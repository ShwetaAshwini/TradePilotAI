using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Infrastructure.ExternalServices;

namespace TradePilot.API.Controllers;

[ApiController]
[Route("api/v1/system")]
public sealed class SystemController : ControllerBase
{
    [HttpGet("status")]
    [AllowAnonymous]
    public IActionResult Status([FromServices] IDataProviderStatus provider) => Ok(new
    {
        application = "TradePilot AI",
        status = "Operational",
        marketData = new { provider.ProviderName, provider.DataMode, provider.IsAvailable },
        timestampUtc = DateTimeOffset.UtcNow
    });
}
