using FluentAssertions;
using Mycroft.Server.Domain.Entities.Identity;
using Xunit;

namespace Mycroft.Server.UnitTests.Domain.Identity;

public sealed class AuthenticationChallengeTests
{
    private static readonly DateTime ISSUED_AT_UTC = new(2026, 10, 17, 12, 0, 0, DateTimeKind.Utc);
    private static readonly Guid USER_ID = Guid.NewGuid();

    [Fact]
    public void Create_ShouldStartPendingAndNotVerifiable()
    {
        AuthenticationChallenge challenge = CreateChallenge();

        challenge.Status.Should().Be(AuthenticationChallengeStatus.PendingDelivery);
        challenge.IsVerifiableAt(ISSUED_AT_UTC).Should().BeFalse();
    }

    [Fact]
    public void TryActivate_ShouldAllowVerificationBeforeExpiration()
    {
        AuthenticationChallenge challenge = CreateChallenge();

        bool activated = challenge.TryActivate(ISSUED_AT_UTC.AddSeconds(1));

        activated.Should().BeTrue();
        challenge.Status.Should().Be(AuthenticationChallengeStatus.Active);
        challenge.IsVerifiableAt(ISSUED_AT_UTC.AddSeconds(1)).Should().BeTrue();
    }

    [Fact]
    public void TryActivate_ShouldTerminalizeChallengeAtExpiration()
    {
        AuthenticationChallenge challenge = CreateChallenge();

        bool activated = challenge.TryActivate(ISSUED_AT_UTC.AddMinutes(15));

        activated.Should().BeFalse();
        challenge.Status.Should().Be(AuthenticationChallengeStatus.Expired);
        challenge.TerminalAtUtc.Should().Be(ISSUED_AT_UTC.AddMinutes(15));
    }

    [Fact]
    public void ExpireIfNecessary_ShouldTerminalizeActiveChallengeAtExpiration()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        DateTime expiration = ISSUED_AT_UTC.AddMinutes(15);

        bool expired = challenge.ExpireIfNecessary(expiration);

        expired.Should().BeTrue();
        challenge.Status.Should().Be(AuthenticationChallengeStatus.Expired);
        challenge.TerminalAtUtc.Should().Be(expiration);
    }

    [Fact]
    public void RecordFailedAttempt_ShouldTerminalizeOnFifthFailure()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        DateTime attemptAtUtc = ISSUED_AT_UTC.AddMinutes(1);

        for (int attempt = 0; attempt < 4; attempt++)
        {
            challenge.RecordFailedAttempt(attemptAtUtc);
        }

        challenge.RecordFailedAttempt(attemptAtUtc);

        challenge.FailedAttempts.Should().Be(5);
        challenge.Status.Should().Be(AuthenticationChallengeStatus.AttemptsExhausted);
        challenge.TerminalAtUtc.Should().Be(attemptAtUtc);
        challenge.IsVerifiableAt(attemptAtUtc).Should().BeFalse();
        Action recordAnotherFailure = () => challenge.RecordFailedAttempt(attemptAtUtc);
        recordAnotherFailure.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Consume_ShouldMakeChallengeTerminalAndSingleUse()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        DateTime consumedAtUtc = ISSUED_AT_UTC.AddMinutes(1);

        challenge.Consume(consumedAtUtc);

        challenge.Status.Should().Be(AuthenticationChallengeStatus.Consumed);
        challenge.ConsumedAtUtc.Should().Be(consumedAtUtc);
        challenge.TerminalAtUtc.Should().Be(consumedAtUtc);
        Action consumeAgain = () => challenge.Consume(consumedAtUtc);
        consumeAgain.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void InheritFailedAttemptsFrom_ShouldCarryPreviousCountToPendingReplacement()
    {
        AuthenticationChallenge previous = CreateActiveChallenge();
        previous.RecordFailedAttempt(ISSUED_AT_UTC.AddMinutes(1));
        previous.RecordFailedAttempt(ISSUED_AT_UTC.AddMinutes(1));
        AuthenticationChallenge replacement = CreateChallenge(Guid.NewGuid());

        replacement.InheritFailedAttemptsFrom(previous);

        replacement.FailedAttempts.Should().Be(2);
        replacement.Status.Should().Be(AuthenticationChallengeStatus.PendingDelivery);
    }

    [Fact]
    public void Invalidate_ShouldSetTerminalStateOnlyOnce()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        DateTime invalidatedAtUtc = ISSUED_AT_UTC.AddMinutes(1);

        challenge.Invalidate(invalidatedAtUtc);
        challenge.Invalidate(invalidatedAtUtc.AddSeconds(10));

        challenge.Status.Should().Be(AuthenticationChallengeStatus.Invalidated);
        challenge.InvalidatedAtUtc.Should().Be(invalidatedAtUtc);
        challenge.TerminalAtUtc.Should().Be(invalidatedAtUtc);
    }

    [Fact]
    public void Create_ShouldRejectNonUtcInstants()
    {
        DateTime localIssuedAt = DateTime.SpecifyKind(ISSUED_AT_UTC, DateTimeKind.Local);

        Action create = () => AuthenticationChallenge.Create(
            Guid.NewGuid(),
            USER_ID,
            "digest",
            localIssuedAt,
            ISSUED_AT_UTC.AddMinutes(15));

        create.Should().Throw<ArgumentException>();
    }

    private static AuthenticationChallenge CreateChallenge(Guid? challengeId = null)
    {
        return AuthenticationChallenge.Create(
            challengeId ?? Guid.NewGuid(),
            USER_ID,
            "digest",
            ISSUED_AT_UTC,
            ISSUED_AT_UTC.AddMinutes(15));
    }

    private static AuthenticationChallenge CreateActiveChallenge()
    {
        AuthenticationChallenge challenge = CreateChallenge();
        challenge.TryActivate(ISSUED_AT_UTC.AddSeconds(1)).Should().BeTrue();
        return challenge;
    }
}