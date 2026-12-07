namespace TradePilot.Application.DTOs;

/// <summary>Inputs for a long or short position sizing calculation.</summary>
public sealed record RiskCalculationRequest
{
    public required decimal AccountBalance { get; init; }
    public required string AccountCurrency { get; init; }
    public required decimal RiskPercentage { get; init; }
    public required decimal EntryPrice { get; init; }
    public required decimal StopLossPrice { get; init; }
    public required decimal TargetPrice { get; init; }
    public required string Direction { get; init; }
    public decimal TransactionCostPerShare { get; init; }
}

/// <summary>Outputs for position sizing and estimated risk/reward calculations.</summary>
public sealed record RiskCalculationResponse(decimal MaximumMonetaryRisk, decimal RiskPerShare, long PositionQuantity, decimal PositionValue, decimal PotentialGrossProfit, decimal PotentialGrossLoss, decimal RiskRewardRatio, decimal EstimatedTransactionCosts, decimal EstimatedNetProfit, decimal EstimatedNetLoss, string AccountCurrency, string Direction);
