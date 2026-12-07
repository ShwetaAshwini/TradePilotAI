using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;

namespace TradePilot.Infrastructure.Services;

public sealed class RiskCalculationService : IRiskCalculationService
{
    public RiskCalculationResponse Calculate(RiskCalculationRequest request)
    {
        if (request.AccountBalance <= 0) throw new ArgumentException("Account balance must be positive.");
        if (request.RiskPercentage is <= 0 or > 10) throw new ArgumentException("Risk percentage must be greater than zero and no more than 10.");
        if (request.EntryPrice <= 0 || request.StopLossPrice <= 0 || request.TargetPrice <= 0) throw new ArgumentException("Prices must be positive.");
        if (request.TransactionCostPerShare < 0) throw new ArgumentException("Transaction cost per share cannot be negative.");

        var direction = request.Direction.Trim().ToUpperInvariant();
        if (direction is not ("LONG" or "SHORT")) throw new ArgumentException("Direction must be LONG or SHORT.");

        decimal riskPerShare;
        decimal rewardPerShare;
        if (direction == "LONG")
        {
            if (request.StopLossPrice >= request.EntryPrice) throw new ArgumentException("For a long trade, stop loss must be below entry.");
            if (request.TargetPrice <= request.EntryPrice) throw new ArgumentException("For a long trade, target must be above entry.");
            riskPerShare = request.EntryPrice - request.StopLossPrice;
            rewardPerShare = request.TargetPrice - request.EntryPrice;
        }
        else
        {
            if (request.StopLossPrice <= request.EntryPrice) throw new ArgumentException("For a short trade, stop loss must be above entry.");
            if (request.TargetPrice >= request.EntryPrice) throw new ArgumentException("For a short trade, target must be below entry.");
            riskPerShare = request.StopLossPrice - request.EntryPrice;
            rewardPerShare = request.EntryPrice - request.TargetPrice;
        }

        var maximumRisk = request.AccountBalance * request.RiskPercentage / 100m;
        var quantity = (long)Math.Floor(maximumRisk / riskPerShare);
        if (quantity <= 0) throw new ArgumentException("Calculated position quantity is zero. Reduce stop-loss distance or risk percentage.");

        var positionValue = quantity * request.EntryPrice;
        var grossProfit = quantity * rewardPerShare;
        var grossLoss = quantity * riskPerShare;
        var costs = quantity * request.TransactionCostPerShare * 2m;
        var riskReward = rewardPerShare / riskPerShare;

        return new RiskCalculationResponse(maximumRisk, riskPerShare, quantity, positionValue, grossProfit, grossLoss, decimal.Round(riskReward, 4), costs, grossProfit - costs, grossLoss + costs, request.AccountCurrency.ToUpperInvariant(), direction);
    }
}
