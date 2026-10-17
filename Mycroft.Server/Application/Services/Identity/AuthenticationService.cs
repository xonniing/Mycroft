using FluentValidation;
using Microsoft.Extensions.Logging;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.Identity;

public sealed class AuthenticationService(
    IUserAuthenticationRepository userAuthenticationRepository,
    IPasswordVerifier passwordVerifier,
    IAuthenticationChallengeRepository authenticationChallengeRepository,
    IOtpCodeGenerator otpCodeGenerator,
    IOtpCodeProtector otpCodeProtector,
    IEmailService emailService,
    IValidator<LoginRequest> loginRequestValidator,
    TimeProvider timeProvider,
    ILogger<AuthenticationService> logger) : IAuthenticationService
{
    private static readonly TimeSpan CHALLENGE_LIFETIME = TimeSpan.FromMinutes(15);

    public async Task<OtpChallengeResponse> LoginAsync(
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

        DateTime issuedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        string code = otpCodeGenerator.GenerateCode();
        AuthenticationChallenge challenge = AuthenticationChallenge.Create(
            Guid.NewGuid(),
            user.Id,
            otpCodeProtector.ComputeDigest(code),
            issuedAtUtc,
            issuedAtUtc.Add(CHALLENGE_LIFETIME));

        await authenticationChallengeRepository.CreatePendingReplacingCurrentAsync(
            challenge,
            issuedAtUtc,
            cancellationToken);

        try
        {
            await emailService.SendOtpAsync(user.Email, code, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            await InvalidatePendingChallengeAsync(challenge.UserId, challenge.Id);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "OTP email delivery failed for challenge {ChallengeId}.", challenge.Id);
            await InvalidatePendingChallengeAsync(challenge.UserId, challenge.Id);
            throw new OtpDeliveryFailedException();
        }

        DateTime activatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        bool activated = await authenticationChallengeRepository.TryActivateAsync(
            challenge.UserId,
            challenge.Id,
            activatedAtUtc,
            cancellationToken);

        if (!activated)
        {
            throw new OtpDeliveryFailedException();
        }

        return new OtpChallengeResponse(challenge.Id);
    }

    private Task<bool> InvalidatePendingChallengeAsync(Guid userId, Guid challengeId)
    {
        return authenticationChallengeRepository.InvalidateAsync(
            userId,
            challengeId,
            timeProvider.GetUtcNow().UtcDateTime,
            CancellationToken.None);
    }
}

public sealed class AuthenticationRejectedException() : Exception("Usuario no autorizado.");

public sealed class OtpDeliveryFailedException() : Exception("OTP delivery failed.");