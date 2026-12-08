using Microsoft.Extensions.Options;
using TradePilot.Infrastructure.Configuration;

namespace TradePilot.Infrastructure.ExternalServices;

public sealed class AlphaVantageProviderStatus : IDataProviderStatus
{
    private readonly AlphaVantageOptions _options;

    public AlphaVantageProviderStatus(IOptions<AlphaVantageOptions> options) => _options = options.Value;

    public string ProviderName => "Alpha Vantage";

    public string DataMode => string.IsNullOrWhiteSpace(_options.ApiKey)
        ? "Unavailable: API key not configured"
        : _options.IntradayEntitlement.Equals("realtime", StringComparison.OrdinalIgnoreCase)
            ? "Configured: real-time entitlement requested for US quotes"
            : "Configured: 15-minute delayed entitlement requested for US quotes";

    public bool IsAvailable => !string.IsNullOrWhiteSpace(_options.ApiKey);
}
