using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.Identity;

internal sealed class AuthenticationChallengeRepository(
    MycroftDbContext dbContext,
    SqlServerAuthenticationChallengeLock authenticationChallengeLock) : IAuthenticationChallengeRepository
{
    public Task<AuthenticationChallenge?> GetByIdAsync(
        Guid challengeId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.AuthenticationChallenges
            .AsNoTracking()
            .SingleOrDefaultAsync(challenge => challenge.Id == challengeId, cancellationToken);
    }

    public Task<AuthenticationChallenge?> GetCurrentByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.AuthenticationChallenges
            .AsNoTracking()
            .SingleOrDefaultAsync(
                challenge => challenge.UserId == userId && challenge.TerminalAtUtc == null,
                cancellationToken);
    }

    public async Task CreatePendingReplacingCurrentAsync(
        AuthenticationChallenge challenge,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        await ExecuteLockedAsync(
            challenge.UserId,
            async attemptCancellationToken =>
            {
                AuthenticationChallenge? currentChallenge = await dbContext.AuthenticationChallenges
                    .SingleOrDefaultAsync(
                        existing => existing.UserId == challenge.UserId && existing.TerminalAtUtc == null,
                        attemptCancellationToken);

                currentChallenge?.Invalidate(utcNow);
                dbContext.AuthenticationChallenges.Add(challenge);
                return true;
            },
            attemptCancellationToken => dbContext.AuthenticationChallenges
                .AsNoTracking()
                .AnyAsync(existing => existing.Id == challenge.Id, attemptCancellationToken),
            cancellationToken);
    }

    public async Task<bool> ReplacePendingAsync(
        Guid userId,
        Guid challengeId,
        AuthenticationChallenge replacement,
        DateTime utcNow,
        DateTime resendAllowedAtUtc,
        CancellationToken cancellationToken = default)
    {
        EnsureUtc(utcNow, nameof(utcNow));
        EnsureUtc(resendAllowedAtUtc, nameof(resendAllowedAtUtc));

        if (replacement.UserId != userId)
        {
            throw new ArgumentException("Replacement challenge must belong to the same user.", nameof(replacement));
        }

        return await ExecuteLockedAsync(
            userId,
            async attemptCancellationToken =>
            {
                AuthenticationChallenge? currentChallenge = await FindByIdForUserAsync(
                    userId,
                    challengeId,
                    attemptCancellationToken);

                if (currentChallenge is null || utcNow < resendAllowedAtUtc)
                {
                    return false;
                }

                currentChallenge.ExpireIfNecessary(utcNow);
                replacement.InheritFailedAttemptsFrom(currentChallenge);
                currentChallenge.Invalidate(utcNow);
                dbContext.AuthenticationChallenges.Add(replacement);
                return true;
            },
            attemptCancellationToken => dbContext.AuthenticationChallenges
                .AsNoTracking()
                .AnyAsync(existing => existing.Id == replacement.Id, attemptCancellationToken),
            cancellationToken);
    }

    public Task<bool> TryActivateAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        return ExecuteLockedAsync(
            userId,
            async attemptCancellationToken =>
            {
                AuthenticationChallenge? challenge = await FindByIdForUserAsync(
                    userId,
                    challengeId,
                    attemptCancellationToken);

                return challenge?.TryActivate(utcNow) ?? false;
            },
            attemptCancellationToken => dbContext.AuthenticationChallenges
                .AsNoTracking()
                .AnyAsync(
                    challenge => challenge.Id == challengeId
                        && challenge.UserId == userId
                        && challenge.Status == AuthenticationChallengeStatus.Active
                        && challenge.TerminalAtUtc == null,
                    attemptCancellationToken),
            cancellationToken);
    }

    public Task<bool> TryConsumeAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        return ExecuteLockedAsync(
            userId,
            async attemptCancellationToken =>
            {
                AuthenticationChallenge? challenge = await FindByIdForUserAsync(
                    userId,
                    challengeId,
                    attemptCancellationToken);

                if (challenge is null)
                {
                    return false;
                }

                challenge.ExpireIfNecessary(utcNow);
                if (!challenge.IsVerifiableAt(utcNow))
                {
                    return false;
                }

                challenge.Consume(utcNow);
                return true;
            },
            attemptCancellationToken => dbContext.AuthenticationChallenges
                .AsNoTracking()
                .AnyAsync(
                    challenge => challenge.Id == challengeId
                        && challenge.UserId == userId
                        && challenge.Status == AuthenticationChallengeStatus.Consumed
                        && challenge.TerminalAtUtc == utcNow,
                    attemptCancellationToken),
            cancellationToken);
    }

    public Task<bool> ExpireIfNecessaryAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        return ExecuteLockedAsync(
            userId,
            async attemptCancellationToken =>
            {
                AuthenticationChallenge? challenge = await FindByIdForUserAsync(
                    userId,
                    challengeId,
                    attemptCancellationToken);

                return challenge?.ExpireIfNecessary(utcNow) ?? false;
            },
            attemptCancellationToken => dbContext.AuthenticationChallenges
                .AsNoTracking()
                .AnyAsync(
                    challenge => challenge.Id == challengeId
                        && challenge.UserId == userId
                        && challenge.TerminalAtUtc == utcNow,
                    attemptCancellationToken),
            cancellationToken);
    }

    public Task<bool> RecordFailedAttemptAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        EnsureUtc(utcNow, nameof(utcNow));
        int expectedFailedAttempts = -1;

        return ExecuteLockedAsync(
            userId,
            async attemptCancellationToken =>
            {
                AuthenticationChallenge? challenge = await FindByIdForUserAsync(
                    userId,
                    challengeId,
                    attemptCancellationToken);

                if (challenge is null)
                {
                    return false;
                }

                challenge.ExpireIfNecessary(utcNow);
                if (!challenge.IsVerifiableAt(utcNow))
                {
                    return false;
                }

                expectedFailedAttempts = challenge.FailedAttempts + 1;
                challenge.RecordFailedAttempt(utcNow);
                return true;
            },
            attemptCancellationToken => expectedFailedAttempts > 0
                ? dbContext.AuthenticationChallenges
                    .AsNoTracking()
                    .AnyAsync(
                        challenge => challenge.Id == challengeId
                            && challenge.UserId == userId
                            && challenge.FailedAttempts >= expectedFailedAttempts,
                        attemptCancellationToken)
                : Task.FromResult(false),
            cancellationToken);
    }

    public Task<bool> InvalidateAsync(
        Guid userId,
        Guid challengeId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        return ExecuteLockedAsync(
            userId,
            async attemptCancellationToken =>
            {
                AuthenticationChallenge? challenge = await FindByIdForUserAsync(
                    userId,
                    challengeId,
                    attemptCancellationToken);

                if (challenge is null || challenge.TerminalAtUtc is not null)
                {
                    return false;
                }

                challenge.Invalidate(utcNow);
                return true;
            },
            attemptCancellationToken => dbContext.AuthenticationChallenges
                .AsNoTracking()
                .AnyAsync(
                    challenge => challenge.Id == challengeId
                        && challenge.UserId == userId
                        && challenge.Status == AuthenticationChallengeStatus.Invalidated,
                    attemptCancellationToken),
            cancellationToken);
    }

    private Task<AuthenticationChallenge?> FindByIdForUserAsync(
        Guid userId,
        Guid challengeId,
        CancellationToken cancellationToken)
    {
        return dbContext.AuthenticationChallenges
            .SingleOrDefaultAsync(
                challenge => challenge.Id == challengeId
                    && challenge.UserId == userId
                    && challenge.TerminalAtUtc == null,
                cancellationToken);
    }

    private async Task<TResult> ExecuteLockedAsync<TResult>(
        Guid userId,
        Func<CancellationToken, Task<TResult>> operation,
        Func<CancellationToken, Task<bool>> verifySucceeded,
        CancellationToken cancellationToken)
    {
        IExecutionStrategy executionStrategy = dbContext.Database.CreateExecutionStrategy();
        TResult result = await executionStrategy.ExecuteInTransactionAsync<TResult>(
            async attemptCancellationToken =>
            {
                dbContext.ChangeTracker.Clear();
                await authenticationChallengeLock.AcquireAsync(userId, attemptCancellationToken);
                TResult operationResult = await operation(attemptCancellationToken);
                await dbContext.SaveChangesAsync(
                    acceptAllChangesOnSuccess: false,
                    attemptCancellationToken);
                return operationResult;
            },
            verifySucceeded,
            IsolationLevel.ReadCommitted,
            cancellationToken);

        dbContext.ChangeTracker.AcceptAllChanges();
        return result;
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The instant must be UTC.", parameterName);
        }
    }
}