namespace TradePilot.Domain.Entities;

public sealed class Exchange
{
    public Guid Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string CountryCode { get; set; }
    public required string CurrencyCode { get; set; }
    public required string TimeZoneId { get; set; }
    public ICollection<Instrument> Instruments { get; set; } = [];
}
