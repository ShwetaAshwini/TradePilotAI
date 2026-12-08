using TradePilot.Application.DTOs;
using TradePilot.Domain.Entities;

namespace TradePilot.Infrastructure.Persistence;

internal static class InstrumentCatalogSeed
{
    internal static readonly Guid NseExchangeId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    internal static readonly Guid BseExchangeId = Guid.Parse("20000000-0000-0000-0000-000000000002");
    internal static readonly Guid NasdaqExchangeId = Guid.Parse("20000000-0000-0000-0000-000000000003");
    internal static readonly Guid NyseExchangeId = Guid.Parse("20000000-0000-0000-0000-000000000004");
    internal static readonly Guid RelianceId = InstrumentId(1);
    internal static readonly Guid InfosysId = InstrumentId(2);
    internal static readonly Guid HdfcId = InstrumentId(3);
    internal static readonly Guid AppleId = InstrumentId(4);

    internal static readonly Exchange[] Exchanges =
    [
        new()
        {
            Id = NseExchangeId,
            Code = "NSE",
            Name = "National Stock Exchange of India",
            CountryCode = "IN",
            CurrencyCode = "INR",
            TimeZoneId = "Asia/Kolkata"
        },
        new()
        {
            Id = BseExchangeId,
            Code = "BSE",
            Name = "Bombay Stock Exchange",
            CountryCode = "IN",
            CurrencyCode = "INR",
            TimeZoneId = "Asia/Kolkata"
        },
        new()
        {
            Id = NasdaqExchangeId,
            Code = "NASDAQ",
            Name = "Nasdaq Stock Market",
            CountryCode = "US",
            CurrencyCode = "USD",
            TimeZoneId = "America/New_York"
        },
        new()
        {
            Id = NyseExchangeId,
            Code = "NYSE",
            Name = "New York Stock Exchange",
            CountryCode = "US",
            CurrencyCode = "USD",
            TimeZoneId = "America/New_York"
        }
    ];

    internal static readonly Instrument[] Instruments =
    [
        CreateInstrument(1, NseExchangeId, "RELIANCE", "Reliance Industries", "Energy"),
        CreateInstrument(2, NseExchangeId, "INFY", "Infosys", "Information Technology"),
        CreateInstrument(3, NseExchangeId, "HDFCBANK", "HDFC Bank", "Financial Services"),
        CreateInstrument(4, NasdaqExchangeId, "AAPL", "Apple Inc.", "Technology"),
        CreateInstrument(5, NseExchangeId, "TCS", "Tata Consultancy Services", "Information Technology"),
        CreateInstrument(6, NseExchangeId, "ICICIBANK", "ICICI Bank", "Financial Services"),
        CreateInstrument(7, NseExchangeId, "SBIN", "State Bank of India", "Financial Services"),
        CreateInstrument(8, NseExchangeId, "BHARTIARTL", "Bharti Airtel", "Telecommunications"),
        CreateInstrument(9, NseExchangeId, "ITC", "ITC Limited", "Consumer Goods"),
        CreateInstrument(10, NseExchangeId, "LT", "Larsen & Toubro", "Industrials"),
        CreateInstrument(11, NseExchangeId, "AXISBANK", "Axis Bank", "Financial Services"),
        CreateInstrument(12, NseExchangeId, "BAJFINANCE", "Bajaj Finance", "Financial Services"),
        CreateInstrument(13, NseExchangeId, "MARUTI", "Maruti Suzuki India", "Automotive"),
        CreateInstrument(14, NseExchangeId, "TATAMOTORS", "Tata Motors", "Automotive"),
        CreateInstrument(15, NseExchangeId, "TATASTEEL", "Tata Steel", "Basic Materials"),
        CreateInstrument(16, NseExchangeId, "WIPRO", "Wipro", "Information Technology"),
        CreateInstrument(17, NseExchangeId, "HINDUNILVR", "Hindustan Unilever", "Consumer Goods"),
        CreateInstrument(18, NseExchangeId, "SUNPHARMA", "Sun Pharmaceutical Industries", "Healthcare"),
        CreateInstrument(19, NseExchangeId, "ONGC", "Oil and Natural Gas Corporation", "Energy"),
        CreateInstrument(20, NseExchangeId, "NTPC", "NTPC Limited", "Utilities"),
        CreateInstrument(21, NseExchangeId, "ADANIENT", "Adani Enterprises", "Industrials"),
        CreateInstrument(22, BseExchangeId, "RELIANCE", "Reliance Industries", "Energy"),
        CreateInstrument(23, BseExchangeId, "INFY", "Infosys", "Information Technology"),
        CreateInstrument(24, BseExchangeId, "HDFCBANK", "HDFC Bank", "Financial Services"),
        CreateInstrument(25, BseExchangeId, "TCS", "Tata Consultancy Services", "Information Technology"),
        CreateInstrument(26, NasdaqExchangeId, "MSFT", "Microsoft Corporation", "Technology"),
        CreateInstrument(27, NasdaqExchangeId, "NVDA", "NVIDIA Corporation", "Technology"),
        CreateInstrument(28, NasdaqExchangeId, "AMZN", "Amazon.com, Inc.", "Consumer Discretionary"),
        CreateInstrument(29, NasdaqExchangeId, "GOOGL", "Alphabet Inc.", "Communication Services"),
        CreateInstrument(30, NasdaqExchangeId, "META", "Meta Platforms, Inc.", "Communication Services"),
        CreateInstrument(31, NasdaqExchangeId, "TSLA", "Tesla, Inc.", "Automotive"),
        CreateInstrument(32, NasdaqExchangeId, "AVGO", "Broadcom Inc.", "Technology"),
        CreateInstrument(33, NasdaqExchangeId, "AMD", "Advanced Micro Devices", "Technology"),
        CreateInstrument(34, NasdaqExchangeId, "NFLX", "Netflix, Inc.", "Communication Services"),
        CreateInstrument(35, NasdaqExchangeId, "INTC", "Intel Corporation", "Technology"),
        CreateInstrument(36, NasdaqExchangeId, "MU", "Micron Technology, Inc.", "Technology"),
        CreateInstrument(37, NasdaqExchangeId, "ORCL", "Oracle Corporation", "Technology"),
        CreateInstrument(38, NasdaqExchangeId, "QCOM", "QUALCOMM Incorporated", "Technology"),
        CreateInstrument(39, NasdaqExchangeId, "COST", "Costco Wholesale Corporation", "Consumer Staples"),
        CreateInstrument(40, NasdaqExchangeId, "PLTR", "Palantir Technologies Inc.", "Technology"),
        CreateInstrument(41, NyseExchangeId, "JPM", "JPMorgan Chase & Co.", "Financial Services"),
        CreateInstrument(42, NyseExchangeId, "V", "Visa Inc.", "Financial Services"),
        CreateInstrument(43, NyseExchangeId, "MA", "Mastercard Incorporated", "Financial Services"),
        CreateInstrument(44, NyseExchangeId, "WMT", "Walmart Inc.", "Consumer Staples"),
        CreateInstrument(45, NyseExchangeId, "XOM", "Exxon Mobil Corporation", "Energy"),
        CreateInstrument(46, NyseExchangeId, "DIS", "The Walt Disney Company", "Communication Services"),
        CreateInstrument(47, NyseExchangeId, "KO", "The Coca-Cola Company", "Consumer Staples"),
        CreateInstrument(48, NyseExchangeId, "GE", "GE Aerospace", "Industrials"),
        CreateInstrument(49, NyseExchangeId, "CVX", "Chevron Corporation", "Energy"),
        CreateInstrument(50, NyseExchangeId, "IBM", "International Business Machines", "Technology")
    ];

    internal static IReadOnlyCollection<InstrumentSearchResponse> Search(string? query, string? exchange)
    {
        var exchanges = Exchanges.ToDictionary(item => item.Id);
        var instruments = Instruments.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(exchange))
            instruments = instruments.Where(item => exchanges[item.ExchangeId].Code.Equals(exchange, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(query))
            instruments = instruments.Where(item =>
                item.Symbol.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                item.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

        return instruments
            .OrderBy(item => item.Symbol, StringComparer.Ordinal)
            .Select(item => new InstrumentSearchResponse(
                item.Id,
                item.Symbol,
                item.Name,
                exchanges[item.ExchangeId].Code,
                item.InstrumentType,
                item.Sector))
            .ToArray();
    }

    private static Instrument CreateInstrument(int ordinal, Guid exchangeId, string symbol, string name, string sector)
        => new()
        {
            Id = InstrumentId(ordinal),
            ExchangeId = exchangeId,
            Symbol = symbol,
            Name = name,
            InstrumentType = "Equity",
            Sector = sector,
            IsActive = true
        };

    private static Guid InstrumentId(int ordinal)
        => Guid.Parse($"10000000-0000-0000-0000-{ordinal:D12}");
}
