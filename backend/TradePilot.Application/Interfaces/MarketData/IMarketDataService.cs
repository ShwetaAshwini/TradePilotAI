using TradePilot.Application.DTOs;

namespace TradePilot.Application.Interfaces.MarketData;

public interface IMarketDataService
{
    Task<IReadOnlyCollection<MarketIndexResponse>> GetOverviewAsync(string market, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<InstrumentSearchResponse>> SearchAsync(string? query, string? exchange, CancellationToken cancellationToken = default);
    Task<InstrumentQuoteResponse> GetQuoteAsync(string symbol, string exchange, CancellationToken cancellationToken = default);
    Task<InstrumentHistoryResponse> GetHistoryAsync(string symbol, string exchange, string timeframe, CancellationToken cancellationToken = default);
}
