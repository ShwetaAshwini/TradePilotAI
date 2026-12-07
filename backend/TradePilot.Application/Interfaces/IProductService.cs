using TradePilot.Application.DTOs;

namespace TradePilot.Application.Interfaces;

public interface IProductService
{
    IReadOnlyCollection<ScannerResult> Scan(ScannerRequest request);
    AiBriefResponse CreateAiBrief(AiBriefRequest request);
    IReadOnlyCollection<MarketNewsResponse> GetNews(string market);
}
