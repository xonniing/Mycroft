using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Domain.Repositories;

public interface IAuthenticationChallengeRepository
{
    Task<AuthenticationChallenge?> GetByIdAsync(
        Guid challengeId,
        CancellationToken cancellationToken = default);

    Task<AuthenticationChallenge?> GetCurrentByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task CreatePendingReplacingCurrentAsync(
        AuthenticationChallenge challenge,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<bool> ReplacePendingAsync(
        Guid userId,
        Guid challengeId,
        AuthenticationChallenge replacement,
        DateTime utcNow,
        DateTime resendAllowedAtUtc,
        CancellationToken cancellationToken = default);

    Task<bool> TryActivateAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<bool> ExpireIfNecessaryAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<bool> TryConsumeAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<bool> RecordFailedAttemptAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<bool> InvalidateAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);
}