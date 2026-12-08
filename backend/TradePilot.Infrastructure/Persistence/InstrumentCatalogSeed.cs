using TradePilot.Domain.Entities;

namespace TradePilot.Infrastructure.Persistence;

internal static class InstrumentCatalogSeed
{
    internal static readonly Guid NseExchangeId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    internal static readonly Guid BseExchangeId = Guid.Parse("20000000-0000-0000-0000-000000000002");
    internal static readonly Guid NasdaqExchangeId = Guid.Parse("20000000-0000-0000-0000-000000000003");
    internal static readonly Guid RelianceId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    internal static readonly Guid InfosysId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    internal static readonly Guid HdfcId = Guid.Parse("10000000-0000-0000-0000-000000000003");
    internal static readonly Guid AppleId = Guid.Parse("10000000-0000-0000-0000-000000000004");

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
        }
    ];

    internal static readonly Instrument[] Instruments =
    [
        new()
        {
            Id = RelianceId,
            ExchangeId = NseExchangeId,
            Symbol = "RELIANCE",
            Name = "Reliance Industries",
            InstrumentType = "Equity",
            Sector = "Energy",
            IsActive = true
        },
        new()
        {
            Id = InfosysId,
            ExchangeId = NseExchangeId,
            Symbol = "INFY",
            Name = "Infosys",
            InstrumentType = "Equity",
            Sector = "Information Technology",
            IsActive = true
        },
        new()
        {
            Id = HdfcId,
            ExchangeId = NseExchangeId,
            Symbol = "HDFCBANK",
            Name = "HDFC Bank",
            InstrumentType = "Equity",
            Sector = "Financial Services",
            IsActive = true
        },
        new()
        {
            Id = AppleId,
            ExchangeId = NasdaqExchangeId,
            Symbol = "AAPL",
            Name = "Apple Inc.",
            InstrumentType = "Equity",
            Sector = "Technology",
            IsActive = true
        }
    ];
}
