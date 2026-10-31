using FluentValidation;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.Identity;

public sealed class AuthenticationService(
    IUserAuthenticationRepository userAuthenticationRepository,
    IPasswordVerifier passwordVerifier,
    IValidator<LoginRequest> loginRequestValidator,
    IJwtTokenService jwtTokenService) : IAuthenticationService
{
    public async Task<AuthenticationResponse> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        await loginRequestValidator.ValidateAndThrowAsync(request, cancellationToken);

        User? user = await userAuthenticationRepository.GetActiveByEmailAsync(
            request.Email,
            cancellationToken);

        if (user is null || !passwordVerifier.Verify(request.Password, user.PasswordHash))
        {
            throw new AuthenticationRejectedException();
        }

        string accessToken = jwtTokenService.CreateAccessToken(
            user.Id,
            user.OrganizationId,
            user.Role,
            user.AccountType);

        return new AuthenticationResponse(accessToken);
    }
}

public sealed class AuthenticationRejectedException() : Exception("Usuario no autorizado.");
