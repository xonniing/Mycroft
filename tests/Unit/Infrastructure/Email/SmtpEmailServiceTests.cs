using FluentAssertions;
using Microsoft.Extensions.Options;
using Mycroft.Server.Infrastructure.Integrations.Email;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Email;

public sealed class SmtpEmailServiceTests
{
    [Fact]
    public async Task SendOtpAsync_ShouldRejectIncompleteSettingsBeforeNetworkAccess()
    {
        SmtpEmailService service = new(Options.Create(new SmtpEmailOptions
        {
            Host = string.Empty,
            Port = 25,
            FromAddress = "no-reply@example.com"
        }));

        Func<Task> send = () => service.SendOtpAsync("person@example.com", "001234");

        await send.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("SMTP email settings are incomplete.");
    }

    [Fact]
    public async Task SendOtpAsync_ShouldRequireUsernameWhenPasswordIsConfigured()
    {
        SmtpEmailService service = new(Options.Create(new SmtpEmailOptions
        {
            Host = "smtp.example.test",
            Port = 587,
            FromAddress = "no-reply@example.test",
            Password = "secret"
        }));

        Func<Task> send = () => service.SendOtpAsync("person@example.test", "001234");

        await send.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("SMTP username is required when a password is configured.");
    }
}