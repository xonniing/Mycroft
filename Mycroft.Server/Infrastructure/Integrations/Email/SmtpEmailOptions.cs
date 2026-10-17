namespace Mycroft.Server.Infrastructure.Integrations.Email;

public sealed class SmtpEmailOptions
{
    public const string SectionName = "Authentication:Email";

    public string Host { get; init; } = string.Empty;
    public int Port { get; init; }
    public string FromAddress { get; init; } = string.Empty;
    public string? UserName { get; init; }
    public string? Password { get; init; }
    public bool EnableSsl { get; init; }
}