using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Mycroft.Server.Application.Ports.Identity;

namespace Mycroft.Server.Infrastructure.Integrations.Email;

internal sealed class SmtpEmailService(IOptions<SmtpEmailOptions> options) : IEmailService
{
    public async Task SendOtpAsync(
        string email,
        string code,
        CancellationToken cancellationToken = default)
    {
        SmtpEmailOptions settings = options.Value;
        Validate(settings);

        using MailMessage message = new(settings.FromAddress, email)
        {
            Subject = "Mycroft sign-in verification code",
            Body = $"Your Mycroft verification code is {code}. It expires in 15 minutes.",
            IsBodyHtml = false
        };

        using SmtpClient client = new(settings.Host, settings.Port)
        {
            EnableSsl = settings.EnableSsl
        };

        if (!string.IsNullOrWhiteSpace(settings.UserName))
        {
            client.Credentials = new NetworkCredential(settings.UserName, settings.Password);
        }

        await client.SendMailAsync(message, cancellationToken);
    }

    private static void Validate(SmtpEmailOptions settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Host)
            || settings.Port is < 1 or > 65535
            || string.IsNullOrWhiteSpace(settings.FromAddress))
        {
            throw new InvalidOperationException("SMTP email settings are incomplete.");
        }

        if (!string.IsNullOrWhiteSpace(settings.Password)
            && string.IsNullOrWhiteSpace(settings.UserName))
        {
            throw new InvalidOperationException("SMTP username is required when a password is configured.");
        }
    }
}