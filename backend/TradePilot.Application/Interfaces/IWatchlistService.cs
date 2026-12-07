using TradePilot.Application.DTOs;

namespace TradePilot.Application.Interfaces;

public interface IWatchlistService
{
    Task<IReadOnlyCollection<WatchlistResponse>> GetAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<WatchlistResponse> CreateAsync(Guid userId, CreateWatchlistRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid watchlistId, CancellationToken cancellationToken = default);
    Task<WatchlistItemResponse> AddItemAsync(Guid userId, Guid watchlistId, AddWatchlistItemRequest request, CancellationToken cancellationToken = default);
    Task DeleteItemAsync(Guid userId, Guid watchlistId, Guid itemId, CancellationToken cancellationToken = default);
}
