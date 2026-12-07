using Microsoft.EntityFrameworkCore;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;
using TradePilot.Domain.Entities;
using TradePilot.Infrastructure.Persistence;

namespace TradePilot.Infrastructure.Repositories;

public sealed class TradingJournalService : ITradingJournalService
{
    private readonly TradePilotDbContext _db;

    public TradingJournalService(TradePilotDbContext db) => _db = db;

    public async Task<IReadOnlyCollection<TradingJournalEntryResponse>> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var entries = await _db.TradingJournalEntries.AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .OrderByDescending(x => x.TradeDateUtc)
            .ToListAsync(cancellationToken);
        return entries.Select(ToResponse).ToArray();
    }

    public async Task<TradingJournalEntryResponse> CreateAsync(Guid userId, CreateJournalEntryRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request.Symbol, request.Direction, request.Status, request.EntryPrice, request.Quantity, request.ExitPrice);
        var entry = new TradingJournalEntry
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Symbol = Normalize(request.Symbol),
            ExchangeCode = NormalizeExchange(request.ExchangeCode),
            Direction = request.Direction.Trim().ToUpperInvariant(),
            EntryPrice = request.EntryPrice,
            ExitPrice = request.ExitPrice,
            Quantity = request.Quantity,
            StopLoss = request.StopLoss,
            TargetPrice = request.TargetPrice,
            RealizedPnl = request.Status.Trim().ToUpperInvariant() == "CLOSED"
                ? CalculatePnl(request.Direction, request.EntryPrice, request.ExitPrice, request.Quantity, request.Fees)
                : null,
            Fees = request.Fees,
            Status = request.Status.Trim().ToUpperInvariant(),
            Setup = TrimOptional(request.Setup, 200),
            Notes = TrimOptional(request.Notes, 4000),
            TradeDateUtc = request.TradeDateUtc
        };
        _db.TradingJournalEntries.Add(entry);
        await _db.SaveChangesAsync(cancellationToken);
        return ToResponse(entry);
    }

    public async Task<TradingJournalEntryResponse> UpdateAsync(Guid userId, Guid entryId, UpdateJournalEntryRequest request, CancellationToken cancellationToken = default)
    {
        var entry = await _db.TradingJournalEntries
            .SingleOrDefaultAsync(x => x.Id == entryId && x.UserId == userId && !x.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Trading journal entry was not found.");
        Validate(request.Symbol, request.Direction, request.Status, request.EntryPrice, request.Quantity, request.ExitPrice);
        entry.Symbol = Normalize(request.Symbol);
        entry.ExchangeCode = NormalizeExchange(request.ExchangeCode);
        entry.Direction = request.Direction.Trim().ToUpperInvariant();
        entry.EntryPrice = request.EntryPrice;
        entry.ExitPrice = request.ExitPrice;
        entry.Quantity = request.Quantity;
        entry.StopLoss = request.StopLoss;
        entry.TargetPrice = request.TargetPrice;
        entry.RealizedPnl = request.Status.Trim().ToUpperInvariant() == "CLOSED"
            ? CalculatePnl(request.Direction, request.EntryPrice, request.ExitPrice, request.Quantity, request.Fees)
            : null;
        entry.Fees = request.Fees;
        entry.Status = request.Status.Trim().ToUpperInvariant();
        entry.Setup = TrimOptional(request.Setup, 200);
        entry.Notes = TrimOptional(request.Notes, 4000);
        entry.TradeDateUtc = request.TradeDateUtc;
        entry.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return ToResponse(entry);
    }

    public async Task DeleteAsync(Guid userId, Guid entryId, CancellationToken cancellationToken = default)
    {
        var entry = await _db.TradingJournalEntries
            .SingleOrDefaultAsync(x => x.Id == entryId && x.UserId == userId && !x.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Trading journal entry was not found.");
        entry.IsDeleted = true;
        entry.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static void Validate(string symbol, string direction, string status, decimal entryPrice, decimal quantity, decimal? exitPrice)
    {
        if (string.IsNullOrWhiteSpace(symbol)) throw new ArgumentException("Symbol is required.");
        if (entryPrice <= 0) throw new ArgumentException("Entry price must be greater than zero.");
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
        if (direction.Trim().ToUpperInvariant() is not ("LONG" or "SHORT")) throw new ArgumentException("Direction must be LONG or SHORT.");
        if (status.Trim().ToUpperInvariant() is not ("OPEN" or "CLOSED" or "CANCELLED")) throw new ArgumentException("Status must be OPEN, CLOSED or CANCELLED.");
        if (exitPrice is <= 0) throw new ArgumentException("Exit price must be greater than zero.");
        if (status.Trim().ToUpperInvariant() == "CLOSED" && exitPrice is null) throw new ArgumentException("Closed trades require an exit price.");
    }

    private static decimal? CalculatePnl(string direction, decimal entry, decimal? exit, decimal quantity, decimal? fees)
    {
        if (exit is null) return null;
        var gross = direction.Trim().ToUpperInvariant() == "SHORT"
            ? (entry - exit.Value) * quantity
            : (exit.Value - entry) * quantity;
        return gross - (fees ?? 0m);
    }

    private static string Normalize(string value) => value.Trim().ToUpperInvariant();
    private static string NormalizeExchange(string value) => string.IsNullOrWhiteSpace(value) ? "NSE" : value.Trim().ToUpperInvariant();
    private static string? TrimOptional(string? value, int maxLength)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim()[..Math.Min(value.Trim().Length, maxLength)];

    private static TradingJournalEntryResponse ToResponse(TradingJournalEntry entry) => new(
        entry.Id, entry.Symbol, entry.ExchangeCode, entry.Direction, entry.EntryPrice, entry.ExitPrice,
        entry.Quantity, entry.StopLoss, entry.TargetPrice, entry.RealizedPnl, entry.Fees, entry.Status,
        entry.Setup, entry.Notes, entry.TradeDateUtc, entry.CreatedAtUtc, entry.UpdatedAtUtc);
}
