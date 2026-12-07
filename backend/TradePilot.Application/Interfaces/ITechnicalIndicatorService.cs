using TradePilot.Application.DTOs;

namespace TradePilot.Application.Interfaces;

public interface ITechnicalIndicatorService
{
    TechnicalAnalysisResponse Calculate(TechnicalAnalysisRequest request);
}
