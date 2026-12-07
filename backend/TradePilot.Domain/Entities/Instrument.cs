namespace TradePilot.Domain.Entities;

public sealed class Instrument
{
    public Guid Id { get; set; }
    public Guid ExchangeId { get; set; }
    public required string Symbol { get; set; }
    public required string Name { get; set; }
    public string InstrumentType { get; set; } = "Equity";
    public string? Sector { get; set; }
    public bool IsActive { get; set; } = true;
    public Exchange Exchange { get; set; } = null!;
}
