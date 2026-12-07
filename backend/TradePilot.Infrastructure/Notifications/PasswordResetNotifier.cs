using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TradePilot.Application.Interfaces;

namespace TradePilot.Infrastructure.Notifications;

public sealed class PasswordResetNotifier : IPasswordResetNotifier
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<PasswordResetNotifier> _logger;

    public PasswordResetNotifier(IConfiguration configuration, ILogger<PasswordResetNotifier> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(string email, string resetToken, CancellationToken cancellationToken = default)
    {
        var host = _configuration["Email:SmtpHost"];
        var from = _configuration["Email:FromAddress"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
        {
            _logger.LogWarning("Password reset requested for {Email}, but SMTP is not configured. No reset email was sent.", email);
            return;
        }

        var port = int.TryParse(_configuration["Email:SmtpPort"], out var configuredPort) ? configuredPort : 587;
        var username = _configuration["Email:Username"];
        var password = _configuration["Email:Password"];
        var frontendUrl = _configuration["Frontend:BaseUrl"] ?? "http://localhost:5173";
        var resetUrl = $"{frontendUrl.TrimEnd('/')}/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(resetToken)}";

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false
        };
        if (!string.IsNullOrWhiteSpace(username)) client.Credentials = new NetworkCredential(username, password);

        using var message = new MailMessage(from, email)
        {
            Subject = "TradePilot AI — Password reset",
            Body = $"Reset your TradePilot AI password using this link: {resetUrl}\n\nIf you did not request this reset, ignore this email.",
            IsBodyHtml = false
        };

#if NET10_0
        await client.SendMailAsync(message, cancellationToken);
#else
        await client.SendMailAsync(message);
#endif
    }
}
