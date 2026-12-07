using TradePilot.Application.DTOs;
using TradePilot.Infrastructure.Services;

namespace TradePilot.UnitTests;

public sealed class RiskCalculationTests
{
    [Fact]
    public void LongTrade_CalculatesPositionSizeAndRatio()
    {
        var service = new RiskCalculationService();

        var result = service.Calculate(new RiskCalculationRequest
        {
            AccountBalance = 100000m,
            AccountCurrency = "INR",
            RiskPercentage = 1m,
            EntryPrice = 100m,
            StopLossPrice = 98m,
            TargetPrice = 104m,
            Direction = "LONG",
            TransactionCostPerShare = 0.10m
        });

        Assert.Equal(1000m, result.MaximumMonetaryRisk);
        Assert.Equal(2m, result.RiskPerShare);
        Assert.Equal(500, result.PositionQuantity);
        Assert.Equal(2m, result.RiskRewardRatio);
    }

    [Fact]
    public void InvalidLongStopLoss_IsRejected()
    {
        var service = new RiskCalculationService();

        Assert.Throws<ArgumentException>(() => service.Calculate(new RiskCalculationRequest
        {
            AccountBalance = 100000m,
            AccountCurrency = "INR",
            RiskPercentage = 1m,
            EntryPrice = 100m,
            StopLossPrice = 102m,
            TargetPrice = 104m,
            Direction = "LONG"
        }));
    }

    [Fact]
    public void NegativeAccountBalance_IsRejected()
    {
        var service = new RiskCalculationService();

        Assert.Throws<ArgumentException>(() => service.Calculate(new RiskCalculationRequest
        {
            AccountBalance = -1m,
            AccountCurrency = "USD",
            RiskPercentage = 1m,
            EntryPrice = 100m,
            StopLossPrice = 98m,
            TargetPrice = 104m,
            Direction = "LONG"
        }));
    }
}
