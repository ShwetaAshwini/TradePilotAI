namespace TradePilot.Application.Interfaces;

public interface IPasswordResetNotifier
{
    Task SendAsync(string email, string resetToken, CancellationToken cancellationToken = default);
}
