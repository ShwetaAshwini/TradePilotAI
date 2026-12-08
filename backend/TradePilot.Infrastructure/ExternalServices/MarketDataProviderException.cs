namespace TradePilot.Infrastructure.ExternalServices;

public sealed class MarketDataProviderException(string message) : Exception(message)
{
}
