using TradePilot.Domain.Entities;

namespace TradePilot.UnitTests;

public sealed class FoundationTests
{
    [Fact]
    public void ApplicationUser_DefaultsToUtcTimezone()
    {
        var user = new ApplicationUser { Id = Guid.NewGuid(), Email = "user@example.com" };

        Assert.Equal("UTC", user.Timezone);
        Assert.False(user.IsDeleted);
    }

    [Fact]
    public void Instrument_IsActiveByDefault()
    {
        var instrument = new Instrument { Id = Guid.NewGuid(), Symbol = "RELIANCE", Name = "Reliance Industries", ExchangeId = Guid.NewGuid() };

        Assert.True(instrument.IsActive);
    }
}
