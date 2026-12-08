using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces.MarketData;
using TradePilot.Infrastructure.Configuration;
using TradePilot.Infrastructure.ExternalServices;
using TradePilot.Infrastructure.Persistence;

namespace TradePilot.Infrastructure.MarketData;

public sealed class AlphaVantageMarketDataService : IMarketDataService
{
    private const string ApiUrl = "https://www.alphavantage.co/query";
    private readonly HttpClient _httpClient;
    private readonly AlphaVantageOptions _options;

    public AlphaVantageMarketDataService(HttpClient httpClient, IOptions<AlphaVantageOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<IReadOnlyCollection<MarketIndexResponse>> GetOverviewAsync(
        string market,
        CancellationToken cancellationToken = default)
    {
        var symbols = market.Equals("US", StringComparison.OrdinalIgnoreCase)
            ? new (string Symbol, string Exchange)[] { ("AAPL", "NASDAQ"), ("MSFT", "NASDAQ"), ("JPM", "NYSE") }
            : new (string Symbol, string Exchange)[] { ("RELIANCE", "BSE"), ("INFY", "BSE"), ("HDFCBANK", "BSE") };

        var overview = new List<MarketIndexResponse>(symbols.Length);
        foreach (var (symbol, exchange) in symbols)
        {
            var quote = await GetQuoteAsync(symbol, exchange, cancellationToken);
            overview.Add(new MarketIndexResponse(
                symbol,
                exchange,
                quote.Currency,
                quote.Price,
                quote.ChangePercent,
                $"Latest trading day: {quote.LatestTradingDay:yyyy-MM-dd}",
                quote.DataSource,
                quote.DataMode,
                quote.RetrievedAtUtc));
        }

        return overview;
    }

    public Task<IReadOnlyCollection<InstrumentSearchResponse>> SearchAsync(
        string? query,
        string? exchange,
        CancellationToken cancellationToken = default)
        => Task.FromResult(InstrumentCatalogSeed.Search(query, exchange));

    public async Task<InstrumentQuoteResponse> GetQuoteAsync(
        string symbol,
        string exchange,
        CancellationToken cancellationToken = default)
    {
        var normalizedSymbol = NormalizeSymbol(symbol);
        var normalizedExchange = NormalizeExchange(exchange);
        var providerSymbol = GetProviderSymbol(normalizedSymbol, normalizedExchange);
        var entitlement = IsUsExchange(normalizedExchange) ? _options.IntradayEntitlement : null;
        using var document = await GetResponseAsync(
            "GLOBAL_QUOTE",
            providerSymbol,
            entitlement,
            cancellationToken);

        if (!document.RootElement.TryGetProperty("Global Quote", out var quote) || quote.ValueKind != JsonValueKind.Object)
            throw new MarketDataProviderException("Alpha Vantage returned no quote for this symbol and exchange.");

        var latestTradingDayText = ReadString(quote, "07. latest trading day");
        if (!DateOnly.TryParseExact(latestTradingDayText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var latestTradingDay))
            throw new MarketDataProviderException("Alpha Vantage returned an invalid trading date.");

        var currency = normalizedExchange is "NSE" or "BSE" ? "INR" : "USD";
        return new InstrumentQuoteResponse(
            normalizedSymbol,
            normalizedExchange,
            currency,
            ReadDecimal(quote, "05. price"),
            ReadDecimal(quote, "02. open"),
            ReadDecimal(quote, "03. high"),
            ReadDecimal(quote, "04. low"),
            ReadDecimal(quote, "08. previous close"),
            ReadDecimal(quote, "09. change"),
            ReadPercentage(quote, "10. change percent"),
            ReadLong(quote, "06. volume"),
            latestTradingDay,
            DateTimeOffset.UtcNow,
            "Alpha Vantage",
            GetQuoteDataMode(normalizedExchange));
    }

    public async Task<InstrumentHistoryResponse> GetHistoryAsync(
        string symbol,
        string exchange,
        string timeframe,
        CancellationToken cancellationToken = default)
    {
        var normalizedSymbol = NormalizeSymbol(symbol);
        var normalizedExchange = NormalizeExchange(exchange);
        var providerSymbol = GetProviderSymbol(normalizedSymbol, normalizedExchange);
        var request = timeframe switch
        {
            "1m" => ("TIME_SERIES_INTRADAY", "1min"),
            "5m" => ("TIME_SERIES_INTRADAY", "5min"),
            "15m" => ("TIME_SERIES_INTRADAY", "15min"),
            "30m" => ("TIME_SERIES_INTRADAY", "30min"),
            "1h" => ("TIME_SERIES_INTRADAY", "60min"),
            "1D" => ("TIME_SERIES_DAILY", (string?)null),
            "1W" => ("TIME_SERIES_WEEKLY", (string?)null),
            "1M" => ("TIME_SERIES_MONTHLY", (string?)null),
            _ => throw new ArgumentException("Choose a supported timeframe.")
        };
        var entitlement = request.Item1 == "TIME_SERIES_INTRADAY" && IsUsExchange(normalizedExchange)
            ? _options.IntradayEntitlement
            : null;

        using var document = await GetResponseAsync(
            request.Item1,
            providerSymbol,
            entitlement,
            cancellationToken,
            request.Item2);

        var series = document.RootElement.EnumerateObject()
            .FirstOrDefault(property => property.Value.ValueKind == JsonValueKind.Object &&
                property.Value.EnumerateObject().Any(point => point.Value.ValueKind == JsonValueKind.Object &&
                    point.Value.TryGetProperty("1. open", out _)));
        if (series.Value.ValueKind != JsonValueKind.Object)
            throw new MarketDataProviderException("Alpha Vantage returned no price history for this symbol and timeframe.");

        var zone = GetExchangeTimeZone(normalizedExchange);
        var candles = new List<PriceCandleResponse>();
        foreach (var point in series.Value.EnumerateObject())
        {
            var localTime = ParseProviderTimestamp(point.Name);
            var timestampUtc = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localTime, zone));
            candles.Add(new PriceCandleResponse(
                timestampUtc,
                ReadDecimal(point.Value, "1. open"),
                ReadDecimal(point.Value, "2. high"),
                ReadDecimal(point.Value, "3. low"),
                ReadDecimal(point.Value, "4. close"),
                ReadLong(point.Value, "5. volume")));
        }

        candles.Sort((left, right) => left.TimestampUtc.CompareTo(right.TimestampUtc));
        return new InstrumentHistoryResponse(
            normalizedSymbol,
            normalizedExchange,
            timeframe,
            "Alpha Vantage",
            GetHistoryDataMode(normalizedExchange, timeframe),
            candles);
    }

    private async Task<JsonDocument> GetResponseAsync(
        string function,
        string symbol,
        string? entitlement,
        CancellationToken cancellationToken,
        string? interval = null)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            throw new MarketDataProviderException("Live market data is not configured. Set the AlphaVantage__ApiKey deployment secret.");

        if (_options.IntradayEntitlement is not ("delayed" or "realtime"))
            throw new MarketDataProviderException("AlphaVantage:IntradayEntitlement must be either 'delayed' or 'realtime'.");

        var parameters = new Dictionary<string, string>
        {
            ["function"] = function,
            ["symbol"] = symbol,
            ["apikey"] = _options.ApiKey
        };
        if (entitlement is not null) parameters["entitlement"] = entitlement;
        if (interval is not null)
        {
            parameters["interval"] = interval;
            parameters["outputsize"] = "compact";
        }

        var query = string.Join("&", parameters.Select(parameter =>
            $"{Uri.EscapeDataString(parameter.Key)}={Uri.EscapeDataString(parameter.Value)}"));
        var requestUri = new Uri($"{ApiUrl}?{query}");
        string responseBody;
        try
        {
            using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
            responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
                throw new MarketDataProviderException($"Alpha Vantage returned HTTP {(int)response.StatusCode}.");
        }
        catch (HttpRequestException)
        {
            throw new MarketDataProviderException("Could not reach Alpha Vantage. Check the provider status and try again.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new MarketDataProviderException("The Alpha Vantage request timed out. Try again.");
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(responseBody);
        }
        catch (JsonException)
        {
            throw new MarketDataProviderException("Alpha Vantage returned an unreadable response.");
        }

        var root = document.RootElement;
        foreach (var errorField in new[] { "Error Message", "Information", "Note" })
        {
            if (root.TryGetProperty(errorField, out var error) && error.ValueKind == JsonValueKind.String)
            {
                var message = error.GetString();
                document.Dispose();
                throw new MarketDataProviderException(string.IsNullOrWhiteSpace(message)
                    ? "Alpha Vantage could not provide this data."
                    : message);
            }
        }

        return document;
    }

    private string GetQuoteDataMode(string exchange)
    {
        if (!IsUsExchange(exchange))
            return "End-of-day / latest available quote; not real-time";
        return _options.IntradayEntitlement.Equals("realtime", StringComparison.OrdinalIgnoreCase)
            ? "Real-time US quote (Alpha Vantage entitlement)"
            : "15-minute delayed US quote (Alpha Vantage entitlement)";
    }

    private string GetHistoryDataMode(string exchange, string timeframe)
    {
        if (timeframe is "1D" or "1W" or "1M")
            return "End-of-day historical bars; not live";
        if (!IsUsExchange(exchange))
            return "Intraday provider history; freshness depends on exchange coverage";
        return _options.IntradayEntitlement.Equals("realtime", StringComparison.OrdinalIgnoreCase)
            ? "Real-time US intraday history (Alpha Vantage entitlement)"
            : "15-minute delayed US intraday history (Alpha Vantage entitlement)";
    }

    private static string NormalizeSymbol(string symbol)
    {
        var normalized = symbol.Trim().ToUpperInvariant();
        if (normalized.Length is 0 or > 30 || normalized.Any(character =>
                !char.IsAsciiLetterOrDigit(character) && character is not '.' and not '-'))
            throw new ArgumentException("Enter a valid stock symbol.");
        return normalized;
    }

    private static string NormalizeExchange(string exchange)
    {
        var normalized = exchange.Trim().ToUpperInvariant();
        if (normalized is not ("NSE" or "BSE" or "NASDAQ" or "NYSE"))
            throw new ArgumentException("Choose NSE, BSE, NASDAQ, or NYSE.");
        return normalized;
    }

    private static string GetProviderSymbol(string symbol, string exchange)
        => exchange is "NSE" or "BSE" ? $"{symbol}.{exchange}" : symbol;

    private static bool IsUsExchange(string exchange) => exchange is "NASDAQ" or "NYSE";

    private static TimeZoneInfo GetExchangeTimeZone(string exchange)
        => TimeZoneInfo.FindSystemTimeZoneById(exchange is "NSE" or "BSE"
            ? "Asia/Kolkata"
            : OperatingSystem.IsWindows() ? "Eastern Standard Time" : "America/New_York");

    private static DateTime ParseProviderTimestamp(string timestamp)
    {
        var formats = new[] { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd" };
        if (!DateTime.TryParseExact(timestamp, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            throw new MarketDataProviderException("Alpha Vantage returned an invalid candle timestamp.");
        return DateTime.SpecifyKind(parsed, DateTimeKind.Unspecified);
    }

    private static string ReadString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.String)
            throw new MarketDataProviderException("Alpha Vantage returned incomplete quote data.");
        return property.GetString() ?? string.Empty;
    }

    private static decimal ReadDecimal(JsonElement element, string propertyName)
    {
        var value = ReadString(element, propertyName);
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
            throw new MarketDataProviderException("Alpha Vantage returned invalid numeric market data.");
        return result;
    }

    private static decimal ReadPercentage(JsonElement element, string propertyName)
        => decimal.TryParse(
            ReadString(element, propertyName).Trim().TrimEnd('%'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var result)
            ? result
            : throw new MarketDataProviderException("Alpha Vantage returned an invalid percentage.");

    private static long ReadLong(JsonElement element, string propertyName)
    {
        var value = ReadString(element, propertyName);
        if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
            throw new MarketDataProviderException("Alpha Vantage returned invalid volume data.");
        return result;
    }
}
