using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/portfolio")]
public sealed class PortfolioController : ControllerBase
{
    private readonly IPortfolioService _portfolio;

    public PortfolioController(IPortfolioService portfolio) => _portfolio = portfolio;

    [HttpGet("transactions")]
    public async Task<ActionResult<IReadOnlyCollection<PortfolioTransactionResponse>>> GetTransactions(CancellationToken cancellationToken)
        => Ok(await _portfolio.GetTransactionsAsync(UserId, cancellationToken));

    [HttpGet("holdings")]
    public async Task<ActionResult<IReadOnlyCollection<PortfolioHoldingResponse>>> GetHoldings(CancellationToken cancellationToken)
        => Ok(await _portfolio.GetHoldingsAsync(UserId, cancellationToken));

    [HttpPost("transactions")]
    public async Task<ActionResult<PortfolioTransactionResponse>> CreateTransaction(CreatePortfolioTransactionRequest request, CancellationToken cancellationToken)
        => Ok(await _portfolio.CreateTransactionAsync(UserId, request, cancellationToken));

    [HttpDelete("transactions/{id:guid}")]
    public async Task<IActionResult> DeleteTransaction(Guid id, CancellationToken cancellationToken)
    {
        await _portfolio.DeleteTransactionAsync(UserId, id, cancellationToken);
        return NoContent();
    }

    private Guid UserId
    {
        get
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : throw new UnauthorizedAccessException("A valid authenticated user is required.");
        }
    }
}
