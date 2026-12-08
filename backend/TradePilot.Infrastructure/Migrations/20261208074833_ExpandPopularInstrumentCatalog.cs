using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TradePilot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExpandPopularInstrumentCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Exchanges",
                columns: new[] { "Id", "Code", "CountryCode", "CurrencyCode", "Name", "TimeZoneId" },
                values: new object[] { new Guid("20000000-0000-0000-0000-000000000004"), "NYSE", "US", "USD", "New York Stock Exchange", "America/New_York" });

            migrationBuilder.InsertData(
                table: "Instruments",
                columns: new[] { "Id", "ExchangeId", "InstrumentType", "IsActive", "Name", "Sector", "Symbol" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000005"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Tata Consultancy Services", "Information Technology", "TCS" },
                    { new Guid("10000000-0000-0000-0000-000000000006"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "ICICI Bank", "Financial Services", "ICICIBANK" },
                    { new Guid("10000000-0000-0000-0000-000000000007"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "State Bank of India", "Financial Services", "SBIN" },
                    { new Guid("10000000-0000-0000-0000-000000000008"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Bharti Airtel", "Telecommunications", "BHARTIARTL" },
                    { new Guid("10000000-0000-0000-0000-000000000009"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "ITC Limited", "Consumer Goods", "ITC" },
                    { new Guid("10000000-0000-0000-0000-000000000010"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Larsen & Toubro", "Industrials", "LT" },
                    { new Guid("10000000-0000-0000-0000-000000000011"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Axis Bank", "Financial Services", "AXISBANK" },
                    { new Guid("10000000-0000-0000-0000-000000000012"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Bajaj Finance", "Financial Services", "BAJFINANCE" },
                    { new Guid("10000000-0000-0000-0000-000000000013"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Maruti Suzuki India", "Automotive", "MARUTI" },
                    { new Guid("10000000-0000-0000-0000-000000000014"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Tata Motors", "Automotive", "TATAMOTORS" },
                    { new Guid("10000000-0000-0000-0000-000000000015"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Tata Steel", "Basic Materials", "TATASTEEL" },
                    { new Guid("10000000-0000-0000-0000-000000000016"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Wipro", "Information Technology", "WIPRO" },
                    { new Guid("10000000-0000-0000-0000-000000000017"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Hindustan Unilever", "Consumer Goods", "HINDUNILVR" },
                    { new Guid("10000000-0000-0000-0000-000000000018"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Sun Pharmaceutical Industries", "Healthcare", "SUNPHARMA" },
                    { new Guid("10000000-0000-0000-0000-000000000019"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Oil and Natural Gas Corporation", "Energy", "ONGC" },
                    { new Guid("10000000-0000-0000-0000-000000000020"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "NTPC Limited", "Utilities", "NTPC" },
                    { new Guid("10000000-0000-0000-0000-000000000021"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Adani Enterprises", "Industrials", "ADANIENT" },
                    { new Guid("10000000-0000-0000-0000-000000000022"), new Guid("20000000-0000-0000-0000-000000000002"), "Equity", true, "Reliance Industries", "Energy", "RELIANCE" },
                    { new Guid("10000000-0000-0000-0000-000000000023"), new Guid("20000000-0000-0000-0000-000000000002"), "Equity", true, "Infosys", "Information Technology", "INFY" },
                    { new Guid("10000000-0000-0000-0000-000000000024"), new Guid("20000000-0000-0000-0000-000000000002"), "Equity", true, "HDFC Bank", "Financial Services", "HDFCBANK" },
                    { new Guid("10000000-0000-0000-0000-000000000025"), new Guid("20000000-0000-0000-0000-000000000002"), "Equity", true, "Tata Consultancy Services", "Information Technology", "TCS" },
                    { new Guid("10000000-0000-0000-0000-000000000026"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Microsoft Corporation", "Technology", "MSFT" },
                    { new Guid("10000000-0000-0000-0000-000000000027"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "NVIDIA Corporation", "Technology", "NVDA" },
                    { new Guid("10000000-0000-0000-0000-000000000028"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Amazon.com, Inc.", "Consumer Discretionary", "AMZN" },
                    { new Guid("10000000-0000-0000-0000-000000000029"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Alphabet Inc.", "Communication Services", "GOOGL" },
                    { new Guid("10000000-0000-0000-0000-000000000030"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Meta Platforms, Inc.", "Communication Services", "META" },
                    { new Guid("10000000-0000-0000-0000-000000000031"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Tesla, Inc.", "Automotive", "TSLA" },
                    { new Guid("10000000-0000-0000-0000-000000000032"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Broadcom Inc.", "Technology", "AVGO" },
                    { new Guid("10000000-0000-0000-0000-000000000033"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Advanced Micro Devices", "Technology", "AMD" },
                    { new Guid("10000000-0000-0000-0000-000000000034"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Netflix, Inc.", "Communication Services", "NFLX" },
                    { new Guid("10000000-0000-0000-0000-000000000035"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Intel Corporation", "Technology", "INTC" },
                    { new Guid("10000000-0000-0000-0000-000000000036"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Micron Technology, Inc.", "Technology", "MU" },
                    { new Guid("10000000-0000-0000-0000-000000000037"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Oracle Corporation", "Technology", "ORCL" },
                    { new Guid("10000000-0000-0000-0000-000000000038"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "QUALCOMM Incorporated", "Technology", "QCOM" },
                    { new Guid("10000000-0000-0000-0000-000000000039"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Costco Wholesale Corporation", "Consumer Staples", "COST" },
                    { new Guid("10000000-0000-0000-0000-000000000040"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Palantir Technologies Inc.", "Technology", "PLTR" },
                    { new Guid("10000000-0000-0000-0000-000000000041"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "JPMorgan Chase & Co.", "Financial Services", "JPM" },
                    { new Guid("10000000-0000-0000-0000-000000000042"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "Visa Inc.", "Financial Services", "V" },
                    { new Guid("10000000-0000-0000-0000-000000000043"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "Mastercard Incorporated", "Financial Services", "MA" },
                    { new Guid("10000000-0000-0000-0000-000000000044"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "Walmart Inc.", "Consumer Staples", "WMT" },
                    { new Guid("10000000-0000-0000-0000-000000000045"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "Exxon Mobil Corporation", "Energy", "XOM" },
                    { new Guid("10000000-0000-0000-0000-000000000046"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "The Walt Disney Company", "Communication Services", "DIS" },
                    { new Guid("10000000-0000-0000-0000-000000000047"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "The Coca-Cola Company", "Consumer Staples", "KO" },
                    { new Guid("10000000-0000-0000-0000-000000000048"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "GE Aerospace", "Industrials", "GE" },
                    { new Guid("10000000-0000-0000-0000-000000000049"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "Chevron Corporation", "Energy", "CVX" },
                    { new Guid("10000000-0000-0000-0000-000000000050"), new Guid("20000000-0000-0000-0000-000000000004"), "Equity", true, "International Business Machines", "Technology", "IBM" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000021"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000022"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000023"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000024"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000025"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000026"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000027"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000028"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000029"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000030"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000031"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000032"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000033"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000034"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000035"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000036"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000037"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000038"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000039"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000040"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000041"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000042"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000043"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000044"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000045"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000046"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000047"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000048"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000049"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000050"));

            migrationBuilder.DeleteData(
                table: "Exchanges",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"));
        }
    }
}
