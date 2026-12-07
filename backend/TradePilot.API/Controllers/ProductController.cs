using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.API.Controllers;

[ApiController]
[Route("api/v1")]
public sealed class ProductController : ControllerBase
{
    private readonly IProductService _product;

    public ProductController(IProductService product) => _product = product;

    [AllowAnonymous]
    [HttpPost("scanner")]
    public ActionResult<IReadOnlyCollection<ScannerResult>> Scan(ScannerRequest request)
        => Ok(_product.Scan(request));

    [AllowAnonymous]
    [HttpPost("ai/brief")]
    public ActionResult<AiBriefResponse> Brief(AiBriefRequest request)
        => Ok(_product.CreateAiBrief(request));

    [AllowAnonymous]
    [HttpGet("news")]
    public ActionResult<IReadOnlyCollection<MarketNewsResponse>> News([FromQuery] string market = "IN")
        => Ok(_product.GetNews(market));
}
