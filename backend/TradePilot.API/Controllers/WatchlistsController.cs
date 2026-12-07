using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/watchlists")]
public sealed class WatchlistsController : ControllerBase
{
    private readonly IWatchlistService _watchlists;

    public WatchlistsController(IWatchlistService watchlists) => _watchlists = watchlists;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WatchlistResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await _watchlists.GetAsync(UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<WatchlistResponse>> Create(CreateWatchlistRequest request, CancellationToken cancellationToken)
        => Created($"api/v1/watchlists", await _watchlists.CreateAsync(UserId, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _watchlists.DeleteAsync(UserId, id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/items")]
    public async Task<ActionResult<WatchlistItemResponse>> AddItem(Guid id, AddWatchlistItemRequest request, CancellationToken cancellationToken)
        => Ok(await _watchlists.AddItemAsync(UserId, id, request, cancellationToken));

    [HttpDelete("{id:guid}/items/{itemId:guid}")]
    public async Task<IActionResult> DeleteItem(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        await _watchlists.DeleteItemAsync(UserId, id, itemId, cancellationToken);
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
