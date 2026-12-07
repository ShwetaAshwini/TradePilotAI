namespace TradePilot.Application.DTOs;

/// <summary>Creates a named watchlist for the authenticated user.</summary>
public sealed record CreateWatchlistRequest
{
    public required string Name { get; init; }
}

/// <summary>Returns a watchlist and its instruments.</summary>
public sealed record WatchlistResponse(Guid Id, string Name, DateTimeOffset CreatedAtUtc, IReadOnlyCollection<WatchlistItemResponse> Items);

/// <summary>Returns an instrument in a watchlist.</summary>
public sealed record WatchlistItemResponse(Guid Id, Guid InstrumentId, string Symbol, string Name, string ExchangeCode, DateTimeOffset AddedAtUtc);

/// <summary>Adds an existing instrument to a watchlist.</summary>
public sealed record AddWatchlistItemRequest
{
    public required Guid InstrumentId { get; init; }
}
