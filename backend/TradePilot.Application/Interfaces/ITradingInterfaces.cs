using TradePilot.Application.DTOs;

namespace TradePilot.Application.Interfaces;

public interface ITradingJournalService
{
    Task<IReadOnlyCollection<TradingJournalEntryResponse>> GetAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<TradingJournalEntryResponse> CreateAsync(Guid userId, CreateJournalEntryRequest request, CancellationToken cancellationToken = default);
    Task<TradingJournalEntryResponse> UpdateAsync(Guid userId, Guid entryId, UpdateJournalEntryRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid entryId, CancellationToken cancellationToken = default);
}

public interface IPortfolioService
{
    Task<IReadOnlyCollection<PortfolioTransactionResponse>> GetTransactionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PortfolioHoldingResponse>> GetHoldingsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<PortfolioTransactionResponse> CreateTransactionAsync(Guid userId, CreatePortfolioTransactionRequest request, CancellationToken cancellationToken = default);
    Task DeleteTransactionAsync(Guid userId, Guid transactionId, CancellationToken cancellationToken = default);
}
