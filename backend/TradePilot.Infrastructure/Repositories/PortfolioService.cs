using Microsoft.EntityFrameworkCore;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;
using TradePilot.Domain.Entities;
using TradePilot.Infrastructure.Persistence;

namespace TradePilot.Infrastructure.Repositories;

public sealed class PortfolioService : IPortfolioService
{
    private readonly TradePilotDbContext _db;

    public PortfolioService(TradePilotDbContext db) => _db = db;

    public async Task<IReadOnlyCollection<PortfolioTransactionResponse>> GetTransactionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var transactions = await _db.PortfolioTransactions.AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .OrderByDescending(x => x.TransactionDateUtc)
            .ToListAsync(cancellationToken);
        return transactions.Select(x => new PortfolioTransactionResponse(
            x.Id, x.Symbol, x.ExchangeCode, x.TransactionType, x.Quantity, x.Price,
            x.Fees, x.TransactionDateUtc, x.Notes, x.CreatedAtUtc)).ToArray();
    }

    public async Task<IReadOnlyCollection<PortfolioHoldingResponse>> GetHoldingsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var transactions = await _db.PortfolioTransactions.AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .OrderBy(x => x.TransactionDateUtc)
            .ToListAsync(cancellationToken);

        var holdings = new Dictionary<(string Symbol, string Exchange), (decimal Quantity, decimal CostBasis, decimal RealizedPnl, decimal Fees)>();
        foreach (var transaction in transactions)
        {
            var key = (transaction.Symbol.Trim().ToUpperInvariant(), transaction.ExchangeCode.Trim().ToUpperInvariant());
            holdings.TryGetValue(key, out var holding);
            var type = transaction.TransactionType.Trim().ToUpperInvariant();
            if (type == "BUY")
            {
                var totalQuantity = holding.Quantity + transaction.Quantity;
                var cost = holding.CostBasis * holding.Quantity + transaction.Price * transaction.Quantity + transaction.Fees;
                holding = (
                    totalQuantity,
                    totalQuantity == 0 ? 0 : cost / totalQuantity,
                    holding.RealizedPnl,
                    holding.Fees + transaction.Fees);
            }
            else if (type == "SELL")
            {
                var soldQuantity = Math.Min(holding.Quantity, transaction.Quantity);
                holding.RealizedPnl += soldQuantity * (transaction.Price - holding.CostBasis) - transaction.Fees;
                holding.Quantity -= transaction.Quantity;
                holding.Fees += transaction.Fees;
            }
            else
            {
                throw new InvalidOperationException("Portfolio transaction type must be BUY or SELL.");
            }
            holdings[key] = holding;
        }

        return holdings
            .Where(x => x.Value.Quantity > 0)
            .Select(x => new PortfolioHoldingResponse(
                x.Key.Symbol,
                x.Key.Exchange,
                x.Value.Quantity,
                x.Value.CostBasis,
                x.Value.Quantity * x.Value.CostBasis,
                x.Value.RealizedPnl,
                x.Value.Fees))
            .OrderBy(x => x.Symbol)
            .ToArray();
    }

    public async Task<PortfolioTransactionResponse> CreateTransactionAsync(Guid userId, CreatePortfolioTransactionRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Symbol)) throw new ArgumentException("Symbol is required.");
        if (request.TransactionType.Trim().ToUpperInvariant() is not ("BUY" or "SELL")) throw new ArgumentException("Transaction type must be BUY or SELL.");
        if (request.Quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
        if (request.Price <= 0) throw new ArgumentException("Price must be greater than zero.");
        if (request.Fees < 0) throw new ArgumentException("Fees cannot be negative.");

        if (request.TransactionType.Trim().ToUpperInvariant() == "SELL")
        {
            var symbol = request.Symbol.Trim().ToUpperInvariant();
            var exchange = string.IsNullOrWhiteSpace(request.ExchangeCode) ? "NSE" : request.ExchangeCode.Trim().ToUpperInvariant();
            var ownedTransactions = await _db.PortfolioTransactions.AsNoTracking()
                .Where(x => x.UserId == userId && !x.IsDeleted && x.Symbol == symbol && x.ExchangeCode == exchange)
                .ToListAsync(cancellationToken);
            var ownedQuantity = ownedTransactions.Sum(x => x.TransactionType == "BUY" ? x.Quantity : -x.Quantity);
            if (request.Quantity > ownedQuantity)
                throw new InvalidOperationException("Sell quantity cannot exceed the available holding.");
        }

        var transaction = new PortfolioTransaction
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Symbol = request.Symbol.Trim().ToUpperInvariant(),
            ExchangeCode = string.IsNullOrWhiteSpace(request.ExchangeCode) ? "NSE" : request.ExchangeCode.Trim().ToUpperInvariant(),
            TransactionType = request.TransactionType.Trim().ToUpperInvariant(),
            Quantity = request.Quantity,
            Price = request.Price,
            Fees = request.Fees,
            TransactionDateUtc = request.TransactionDateUtc,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim()[..Math.Min(request.Notes.Trim().Length, 2000)]
        };
        _db.PortfolioTransactions.Add(transaction);
        await _db.SaveChangesAsync(cancellationToken);
        return new PortfolioTransactionResponse(
            transaction.Id, transaction.Symbol, transaction.ExchangeCode, transaction.TransactionType,
            transaction.Quantity, transaction.Price, transaction.Fees, transaction.TransactionDateUtc,
            transaction.Notes, transaction.CreatedAtUtc);
    }

    public async Task DeleteTransactionAsync(Guid userId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        var transaction = await _db.PortfolioTransactions
            .SingleOrDefaultAsync(x => x.Id == transactionId && x.UserId == userId && !x.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Portfolio transaction was not found.");
        transaction.IsDeleted = true;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
