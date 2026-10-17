namespace Mycroft.Server.Application.Ports.Identity;

public interface IEmailService
{
    Task SendOtpAsync(
        string email,
        string code,
        CancellationToken cancellationToken = default);
}