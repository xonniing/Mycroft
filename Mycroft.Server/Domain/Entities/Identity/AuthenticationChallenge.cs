namespace Mycroft.Server.Domain.Entities.Identity;

public sealed class AuthenticationChallenge
{
    private const int MAX_FAILED_ATTEMPTS = 5;

    public Guid Id { get; }
    public Guid UserId { get; }
    public string CodeDigest { get; }
    public DateTime IssuedAtUtc { get; }
    public DateTime ExpiresAtUtc { get; }
    public AuthenticationChallengeStatus Status { get; private set; }
    public int FailedAttempts { get; private set; }
    public DateTime? ConsumedAtUtc { get; private set; }
    public DateTime? InvalidatedAtUtc { get; private set; }
    public DateTime? TerminalAtUtc { get; private set; }

    private AuthenticationChallenge(
        Guid id,
        Guid userId,
        string codeDigest,
        DateTime issuedAtUtc,
        DateTime expiresAtUtc)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Challenge identifier cannot be empty.", nameof(id));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User identifier cannot be empty.", nameof(userId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(codeDigest);
        EnsureUtc(issuedAtUtc, nameof(issuedAtUtc));
        EnsureUtc(expiresAtUtc, nameof(expiresAtUtc));

        if (expiresAtUtc <= issuedAtUtc)
        {
            throw new ArgumentException("Challenge expiration must be later than its issue time.", nameof(expiresAtUtc));
        }

        Id = id;
        UserId = userId;
        CodeDigest = codeDigest;
        IssuedAtUtc = issuedAtUtc;
        ExpiresAtUtc = expiresAtUtc;
        Status = AuthenticationChallengeStatus.PendingDelivery;
    }

    public static AuthenticationChallenge Create(
        Guid id,
        Guid userId,
        string codeDigest,
        DateTime issuedAtUtc,
        DateTime expiresAtUtc)
    {
        return new AuthenticationChallenge(id, userId, codeDigest, issuedAtUtc, expiresAtUtc);
    }

    public bool TryActivate(DateTime utcNow)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        if (Status != AuthenticationChallengeStatus.PendingDelivery)
        {
            return false;
        }

        if (utcNow >= ExpiresAtUtc)
        {
            MarkTerminal(AuthenticationChallengeStatus.Expired, utcNow);
            return false;
        }

        if (utcNow < IssuedAtUtc)
        {
            throw new ArgumentOutOfRangeException(nameof(utcNow), "Activation time cannot precede issue time.");
        }

        Status = AuthenticationChallengeStatus.Active;
        return true;
    }

    public bool IsVerifiableAt(DateTime utcNow)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        return Status == AuthenticationChallengeStatus.Active
            && utcNow >= IssuedAtUtc
            && utcNow < ExpiresAtUtc
            && FailedAttempts < MAX_FAILED_ATTEMPTS;
    }

    public void RecordFailedAttempt(DateTime utcNow)
    {
        EnsureCanBeVerifiedAt(utcNow);
        FailedAttempts++;

        if (FailedAttempts == MAX_FAILED_ATTEMPTS)
        {
            MarkTerminal(AuthenticationChallengeStatus.AttemptsExhausted, utcNow);
        }
    }

    public void Consume(DateTime utcNow)
    {
        EnsureCanBeVerifiedAt(utcNow);
        Status = AuthenticationChallengeStatus.Consumed;
        ConsumedAtUtc = utcNow;
        TerminalAtUtc = utcNow;
    }

    public void Invalidate(DateTime utcNow)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        if (TerminalAtUtc is null)
        {
            InvalidatedAtUtc ??= utcNow;
            MarkTerminal(AuthenticationChallengeStatus.Invalidated, utcNow);
        }
    }

    public void InheritFailedAttemptsFrom(AuthenticationChallenge previousChallenge)
    {
        ArgumentNullException.ThrowIfNull(previousChallenge);

        if (Status != AuthenticationChallengeStatus.PendingDelivery
            || FailedAttempts != 0
            || UserId != previousChallenge.UserId
            || previousChallenge.FailedAttempts >= MAX_FAILED_ATTEMPTS)
        {
            throw new InvalidOperationException("Failed attempts can only be inherited by a pending challenge for the same user.");
        }

        FailedAttempts = previousChallenge.FailedAttempts;
    }

    public bool ExpireIfNecessary(DateTime utcNow)
    {
        EnsureUtc(utcNow, nameof(utcNow));

        if (TerminalAtUtc is null
            && Status is AuthenticationChallengeStatus.PendingDelivery or AuthenticationChallengeStatus.Active
            && utcNow >= ExpiresAtUtc)
        {
            MarkTerminal(AuthenticationChallengeStatus.Expired, utcNow);
            return true;
        }

        return false;
    }

    private void EnsureCanBeVerifiedAt(DateTime utcNow)
    {
        if (!IsVerifiableAt(utcNow))
        {
            throw new InvalidOperationException("Authentication challenge is not verifiable.");
        }
    }

    private void MarkTerminal(AuthenticationChallengeStatus status, DateTime utcNow)
    {
        Status = status;
        TerminalAtUtc = utcNow;
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The instant must be UTC.", parameterName);
        }
    }
}