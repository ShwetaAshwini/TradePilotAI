using TradePilot.Application.DTOs;
using TradePilot.Infrastructure.Services;

namespace TradePilot.UnitTests;

public sealed class MockProductServiceTests
{
    [Fact]
    public void RiskQuestion_ReturnsSymbolAwareEducationalRiskChecklist()
    {
        var service = new MockProductService();

        var result = service.CreateAiBrief(new AiBriefRequest
        {
            Message = "Review my risk plan",
            Symbol = "reliance",
            Exchange = "nse"
        });

        Assert.Contains("RELIANCE (NSE)", result.Reply);
        Assert.Contains("position-size formula", result.Reply);
        Assert.Contains("no position size or trade signal is calculated", result.Reply);
        Assert.Contains("Simulated", result.DataMode);
    }

    [Fact]
    public void MarketQuestion_DoesNotClaimAccessToLivePrices()
    {
        var service = new MockProductService();

        var result = service.CreateAiBrief(new AiBriefRequest
        {
            Message = "What is the current market trend?",
            Symbol = "AAPL",
            Exchange = "NASDAQ"
        });

        Assert.Contains("cannot access current quotes", result.Reply);
        Assert.DoesNotContain("current price is", result.Reply, StringComparison.OrdinalIgnoreCase);
    }
}
