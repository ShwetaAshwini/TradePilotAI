namespace TradePilot.Infrastructure.ExternalServices;

public sealed class MockMarketDataProviderStatus : IDataProviderStatus
{
    public string ProviderName => "TradePilot Mock Provider";
    public string DataMode => "Simulated";
    public bool IsAvailable => true;
}
