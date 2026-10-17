using FluentValidation;
using Microsoft.Extensions.Logging;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.Identity;

public sealed class OtpVerificationService(
    IAuthenticationChallengeRepository authenticationChallengeRepository,
    IUserAuthenticationRepository userAuthenticationRepository,
    IOtpCodeGenerator otpCodeGenerator,
    IOtpCodeProtector otpCodeProtector,
    IEmailService emailService,
    IJwtTokenService jwtTokenService,
    IValidator<VerifyOtpRequest> verifyOtpRequestValidator,
    IValidator<ResendOtpRequest> resendOtpRequestValidator,
    TimeProvider timeProvider,
    ILogger<OtpVerificationService> logger) : IOtpVerificationService
{
    private static readonly TimeSpan CHALLENGE_LIFETIME = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan RESEND_INTERVAL = TimeSpan.FromSeconds(60);

    public async Task<AuthenticationResponse> VerifyAsync(
        VerifyOtpRequest request,
        CancellationToken cancellationToken = default)
    {
        await verifyOtpRequestValidator.ValidateAndThrowAsync(request, cancellationToken);

        DateTime utcNow = timeProvider.GetUtcNow().UtcDateTime;
        AuthenticationChallenge? challenge = await authenticationChallengeRepository.GetByIdAsync(
            request.ChallengeId,
            cancellationToken);

        if (challenge is null)
        {
            throw new AuthenticationRejectedException();
        }

        if (!challenge.IsVerifiableAt(utcNow))
        {
            await authenticationChallengeRepository.ExpireIfNecessaryAsync(
                challenge.UserId,
                challenge.Id,
                utcNow,
                cancellationToken);
            throw new AuthenticationRejectedException();
        }

        if (!otpCodeProtector.Verify(request.Code, challenge.CodeDigest))
        {
            await authenticationChallengeRepository.RecordFailedAttemptAsync(
                challenge.UserId,
                challenge.Id,
                utcNow,
                cancellationToken);
            throw new AuthenticationRejectedException();
        }

        bool consumed = await authenticationChallengeRepository.TryConsumeAsync(
            challenge.UserId,
            challenge.Id,
            utcNow,
            cancellationToken);

        if (!consumed)
        {
            throw new AuthenticationRejectedException();
        }

        User? user = await userAuthenticationRepository.GetActiveByIdAsync(
            challenge.UserId,
            cancellationToken);

        if (user is null)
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

    public async Task<OtpChallengeResponse> ResendAsync(
        ResendOtpRequest request,
        CancellationToken cancellationToken = default)
    {
        await resendOtpRequestValidator.ValidateAndThrowAsync(request, cancellationToken);

        AuthenticationChallenge? currentChallenge = await authenticationChallengeRepository.GetByIdAsync(
            request.ChallengeId,
            cancellationToken);
        if (currentChallenge is null)
        {
            throw new AuthenticationRejectedException();
        }

        DateTime utcNow = timeProvider.GetUtcNow().UtcDateTime;
        DateTime resendAllowedAtUtc = currentChallenge.IssuedAtUtc.Add(RESEND_INTERVAL);
        if (utcNow < resendAllowedAtUtc)
        {
            throw new AuthenticationRejectedException();
        }

        User? user = await userAuthenticationRepository.GetActiveByIdAsync(
            currentChallenge.UserId,
            cancellationToken);
        if (user is null)
        {
            throw new AuthenticationRejectedException();
        }

        string code = otpCodeGenerator.GenerateCode();
        string codeDigest = otpCodeProtector.ComputeDigest(code);

        AuthenticationChallenge replacement = AuthenticationChallenge.Create(
            Guid.NewGuid(),
            currentChallenge.UserId,
            codeDigest,
            utcNow,
            utcNow.Add(CHALLENGE_LIFETIME));

        bool replaced = await authenticationChallengeRepository.ReplacePendingAsync(
            currentChallenge.UserId,
            currentChallenge.Id,
            replacement,
            utcNow,
            resendAllowedAtUtc,
            cancellationToken);
        if (!replaced)
        {
            throw new AuthenticationRejectedException();
        }

        try
        {
            await emailService.SendOtpAsync(user.Email, code, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            await InvalidatePendingChallengeAsync(replacement.UserId, replacement.Id);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "OTP email delivery failed for challenge {ChallengeId}.", replacement.Id);
            await InvalidatePendingChallengeAsync(replacement.UserId, replacement.Id);
            throw new OtpDeliveryFailedException();
        }

        bool activated = await authenticationChallengeRepository.TryActivateAsync(
            replacement.UserId,
            replacement.Id,
            timeProvider.GetUtcNow().UtcDateTime,
            cancellationToken);
        if (!activated)
        {
            throw new OtpDeliveryFailedException();
        }

        return new OtpChallengeResponse(replacement.Id);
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