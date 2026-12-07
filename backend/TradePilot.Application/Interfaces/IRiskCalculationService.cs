using TradePilot.Application.DTOs;

namespace TradePilot.Application.Interfaces;

public interface IRiskCalculationService
{
    RiskCalculationResponse Calculate(RiskCalculationRequest request);
}
