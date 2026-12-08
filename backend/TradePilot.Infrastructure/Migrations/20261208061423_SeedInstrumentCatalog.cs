using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TradePilot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedInstrumentCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Exchanges",
                columns: new[] { "Id", "Code", "CountryCode", "CurrencyCode", "Name", "TimeZoneId" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), "NSE", "IN", "INR", "National Stock Exchange of India", "Asia/Kolkata" },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "BSE", "IN", "INR", "Bombay Stock Exchange", "Asia/Kolkata" },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "NASDAQ", "US", "USD", "Nasdaq Stock Market", "America/New_York" }
                });

            migrationBuilder.InsertData(
                table: "Instruments",
                columns: new[] { "Id", "ExchangeId", "InstrumentType", "IsActive", "Name", "Sector", "Symbol" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Reliance Industries", "Energy", "RELIANCE" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "Infosys", "Information Technology", "INFY" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), new Guid("20000000-0000-0000-0000-000000000001"), "Equity", true, "HDFC Bank", "Financial Services", "HDFCBANK" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), new Guid("20000000-0000-0000-0000-000000000003"), "Equity", true, "Apple Inc.", "Technology", "AAPL" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Exchanges",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Instruments",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Exchanges",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Exchanges",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"));
        }
    }
}
