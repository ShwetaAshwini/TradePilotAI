namespace TradePilot.Infrastructure.Configuration;

public sealed class AlphaVantageOptions
{
    public const string SectionName = "AlphaVantage";

    public string ApiKey { get; set; } = string.Empty;
    public string IntradayEntitlement { get; set; } = "delayed";
}
