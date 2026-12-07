using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/journal")]
public sealed class TradingJournalController : ControllerBase
{
    private readonly ITradingJournalService _journal;

    public TradingJournalController(ITradingJournalService journal) => _journal = journal;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<TradingJournalEntryResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await _journal.GetAsync(UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<TradingJournalEntryResponse>> Create(CreateJournalEntryRequest request, CancellationToken cancellationToken)
        => Ok(await _journal.CreateAsync(UserId, request, cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TradingJournalEntryResponse>> Update(Guid id, UpdateJournalEntryRequest request, CancellationToken cancellationToken)
        => Ok(await _journal.UpdateAsync(UserId, id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _journal.DeleteAsync(UserId, id, cancellationToken);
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
