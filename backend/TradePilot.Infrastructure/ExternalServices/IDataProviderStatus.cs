namespace TradePilot.Infrastructure.ExternalServices;

public interface IDataProviderStatus
{
    string ProviderName { get; }
    string DataMode { get; }
    bool IsAvailable { get; }
}
