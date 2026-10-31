using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Services.Identity;

public interface IAuthenticationService
{
    Task<AuthenticationResponse> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}