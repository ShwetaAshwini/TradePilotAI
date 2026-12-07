using TradePilot.Application.DTOs;

namespace TradePilot.Application.Interfaces.MarketData;

public interface IMockMarketDataService
{
    IReadOnlyCollection<MarketIndexResponse> GetOverview(string market);
    IReadOnlyCollection<InstrumentSearchResponse> Search(string? query, string? exchange);
    InstrumentHistoryResponse GetHistory(string symbol, string exchange, string timeframe);
}
