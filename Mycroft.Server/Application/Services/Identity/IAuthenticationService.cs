using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Services.Identity;

public interface IAuthenticationService
{
    Task<OtpChallengeResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}