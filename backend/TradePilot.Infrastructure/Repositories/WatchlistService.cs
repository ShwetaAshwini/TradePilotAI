using Microsoft.EntityFrameworkCore;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;
using TradePilot.Domain.Entities;
using TradePilot.Infrastructure.Persistence;

namespace TradePilot.Infrastructure.Repositories;

public sealed class WatchlistService : IWatchlistService
{
    private readonly TradePilotDbContext _db;

    public WatchlistService(TradePilotDbContext db) => _db = db;

    public async Task<IReadOnlyCollection<WatchlistResponse>> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var lists = await _db.Watchlists.AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .Include(x => x.Items).ThenInclude(x => x.Instrument).ThenInclude(x => x.Exchange)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return lists.Select(ToResponse).ToArray();
    }

    public async Task<WatchlistResponse> CreateAsync(Guid userId, CreateWatchlistRequest request, CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        if (name.Length is < 1 or > 100) throw new ArgumentException("Watchlist name must contain 1 to 100 characters.");

        var exists = await _db.Watchlists.AnyAsync(x => x.UserId == userId && !x.IsDeleted && x.Name == name, cancellationToken);
        if (exists) throw new InvalidOperationException("A watchlist with this name already exists.");

        var watchlist = new Watchlist { Id = Guid.NewGuid(), UserId = userId, Name = name };
        _db.Watchlists.Add(watchlist);
        await _db.SaveChangesAsync(cancellationToken);
        return ToResponse(watchlist);
    }

    public async Task DeleteAsync(Guid userId, Guid watchlistId, CancellationToken cancellationToken = default)
    {
        var watchlist = await _db.Watchlists.SingleOrDefaultAsync(x => x.Id == watchlistId && x.UserId == userId && !x.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Watchlist was not found.");
        watchlist.IsDeleted = true;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<WatchlistItemResponse> AddItemAsync(Guid userId, Guid watchlistId, AddWatchlistItemRequest request, CancellationToken cancellationToken = default)
    {
        var watchlist = await _db.Watchlists.Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.Id == watchlistId && x.UserId == userId && !x.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Watchlist was not found.");

        var instrument = await _db.Instruments.Include(x => x.Exchange)
            .SingleOrDefaultAsync(x => x.Id == request.InstrumentId && x.IsActive, cancellationToken)
            ?? throw new KeyNotFoundException("Instrument was not found.");

        if (await _db.WatchlistItems.AnyAsync(x => x.WatchlistId == watchlistId && x.InstrumentId == instrument.Id, cancellationToken))
            throw new InvalidOperationException("Instrument is already in this watchlist.");

        var item = new WatchlistItem { Id = Guid.NewGuid(), WatchlistId = watchlistId, InstrumentId = instrument.Id };
        _db.WatchlistItems.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return new WatchlistItemResponse(item.Id, instrument.Id, instrument.Symbol, instrument.Name, instrument.Exchange.Code, item.AddedAtUtc);
    }

    public async Task DeleteItemAsync(Guid userId, Guid watchlistId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var item = await _db.WatchlistItems.Include(x => x.Watchlist)
            .SingleOrDefaultAsync(x => x.Id == itemId && x.WatchlistId == watchlistId && x.Watchlist.UserId == userId && !x.Watchlist.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Watchlist item was not found.");
        _db.WatchlistItems.Remove(item);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static WatchlistResponse ToResponse(Watchlist watchlist)
    {
        var items = watchlist.Items?.Select(item => new WatchlistItemResponse(
            item.Id,
            item.InstrumentId,
            item.Instrument.Symbol,
            item.Instrument.Name,
            item.Instrument.Exchange.Code,
            item.AddedAtUtc)).ToArray() ?? [];
        return new WatchlistResponse(watchlist.Id, watchlist.Name, watchlist.CreatedAtUtc, items);
    }
}
