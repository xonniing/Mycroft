using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Validators.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Identity;

public sealed class OtpVerificationServiceTests
{
    private static readonly DateTime ISSUED_AT_UTC = new(2026, 10, 17, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime NOW_UTC = ISSUED_AT_UTC.AddMinutes(1);
    private static readonly Guid USER_ID = Guid.NewGuid();
    private static readonly Guid ORGANIZATION_ID = Guid.NewGuid();
    private const string OTP_CODE = "001234";
    private const string ACCESS_TOKEN = "access-token";

    [Fact]
    public async Task VerifyAsync_ShouldConsumeOtpBeforeIssuingAccessToken()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        User user = CreateUser();
        OtpVerificationServiceFixture fixture = new();
        fixture.ChallengeRepository
            .Setup(repository => repository.GetByIdAsync(challenge.Id, CancellationToken.None))
            .ReturnsAsync(challenge);
        fixture.OtpProtector.Setup(protector => protector.Verify(OTP_CODE, "digest")).Returns(true);
        fixture.ChallengeRepository
            .Setup(repository => repository.TryConsumeAsync(USER_ID, challenge.Id, NOW_UTC, CancellationToken.None))
            .ReturnsAsync(true);
        fixture.UserRepository.Setup(repository => repository.GetActiveByIdAsync(USER_ID, CancellationToken.None)).ReturnsAsync(user);
        fixture.JwtTokenService
            .Setup(service => service.CreateAccessToken(USER_ID, ORGANIZATION_ID, user.Role, user.AccountType))
            .Returns(ACCESS_TOKEN);

        AuthenticationResponse response = await fixture.CreateService().VerifyAsync(new VerifyOtpRequest(challenge.Id, OTP_CODE));

        response.AccessToken.Should().Be(ACCESS_TOKEN);
        fixture.ChallengeRepository.Verify(repository => repository.TryConsumeAsync(USER_ID, challenge.Id, NOW_UTC, CancellationToken.None), Times.Once);
        fixture.JwtTokenService.Verify(service => service.CreateAccessToken(USER_ID, ORGANIZATION_ID, user.Role, user.AccountType), Times.Once);
    }

    [Fact]
    public async Task VerifyAsync_ShouldRecordFailureAndRejectIncorrectOtp()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        OtpVerificationServiceFixture fixture = new();
        fixture.ChallengeRepository
            .Setup(repository => repository.GetByIdAsync(challenge.Id, CancellationToken.None))
            .ReturnsAsync(challenge);
        fixture.OtpProtector.Setup(protector => protector.Verify("999999", "digest")).Returns(false);
        fixture.ChallengeRepository
            .Setup(repository => repository.RecordFailedAttemptAsync(USER_ID, challenge.Id, NOW_UTC, CancellationToken.None))
            .ReturnsAsync(true);

        Func<Task> verify = () => fixture.CreateService().VerifyAsync(new VerifyOtpRequest(challenge.Id, "999999"));

        await verify.Should().ThrowAsync<AuthenticationRejectedException>();
        fixture.ChallengeRepository.Verify(repository => repository.RecordFailedAttemptAsync(USER_ID, challenge.Id, NOW_UTC, CancellationToken.None), Times.Once);
        fixture.JwtTokenService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task VerifyAsync_ShouldRejectExpiredChallengeWithoutCheckingOtp()
    {
        AuthenticationChallenge challenge = AuthenticationChallenge.Create(
            Guid.NewGuid(), USER_ID, "digest", ISSUED_AT_UTC.AddMinutes(-15), ISSUED_AT_UTC);
        challenge.TryActivate(ISSUED_AT_UTC.AddMinutes(-14)).Should().BeTrue();
        OtpVerificationServiceFixture fixture = new();
        fixture.ChallengeRepository
            .Setup(repository => repository.GetByIdAsync(challenge.Id, CancellationToken.None))
            .ReturnsAsync(challenge);
        fixture.ChallengeRepository
            .Setup(repository => repository.ExpireIfNecessaryAsync(USER_ID, challenge.Id, NOW_UTC, CancellationToken.None))
            .ReturnsAsync(true);

        Func<Task> verify = () => fixture.CreateService().VerifyAsync(new VerifyOtpRequest(challenge.Id, OTP_CODE));

        await verify.Should().ThrowAsync<AuthenticationRejectedException>();
        fixture.OtpProtector.VerifyNoOtherCalls();
        fixture.JwtTokenService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task VerifyAsync_ShouldRejectWhenRepositoryCannotConsumeChallenge()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        OtpVerificationServiceFixture fixture = new();
        fixture.ChallengeRepository
            .Setup(repository => repository.GetByIdAsync(challenge.Id, CancellationToken.None))
            .ReturnsAsync(challenge);
        fixture.OtpProtector.Setup(protector => protector.Verify(OTP_CODE, "digest")).Returns(true);
        fixture.ChallengeRepository
            .Setup(repository => repository.TryConsumeAsync(USER_ID, challenge.Id, NOW_UTC, CancellationToken.None))
            .ReturnsAsync(false);

        Func<Task> verify = () => fixture.CreateService().VerifyAsync(new VerifyOtpRequest(challenge.Id, OTP_CODE));

        await verify.Should().ThrowAsync<AuthenticationRejectedException>();
        fixture.UserRepository.VerifyNoOtherCalls();
        fixture.JwtTokenService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResendAsync_ShouldRejectBeforeSixtySecondWindow()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        OtpVerificationServiceFixture fixture = new(ISSUED_AT_UTC.AddSeconds(59));
        fixture.ChallengeRepository
            .Setup(repository => repository.GetByIdAsync(challenge.Id, CancellationToken.None))
            .ReturnsAsync(challenge);

        Func<Task> resend = () => fixture.CreateService().ResendAsync(new ResendOtpRequest(challenge.Id));

        await resend.Should().ThrowAsync<AuthenticationRejectedException>();
        fixture.UserRepository.VerifyNoOtherCalls();
        fixture.EmailService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResendAsync_ShouldReplaceAndActivateChallengeAtSixtySeconds()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        User user = CreateUser();
        OtpVerificationServiceFixture fixture = new(ISSUED_AT_UTC.AddSeconds(60));
        AuthenticationChallenge? replacement = null;
        fixture.ChallengeRepository
            .Setup(repository => repository.GetByIdAsync(challenge.Id, CancellationToken.None))
            .ReturnsAsync(challenge);
        fixture.UserRepository.Setup(repository => repository.GetActiveByIdAsync(USER_ID, CancellationToken.None)).ReturnsAsync(user);
        fixture.OtpGenerator.Setup(generator => generator.GenerateCode()).Returns(OTP_CODE);
        fixture.OtpProtector.Setup(protector => protector.ComputeDigest(OTP_CODE)).Returns("replacement-digest");
        fixture.ChallengeRepository
            .Setup(repository => repository.ReplacePendingAsync(
                USER_ID,
                challenge.Id,
                It.IsAny<AuthenticationChallenge>(),
                ISSUED_AT_UTC.AddSeconds(60),
                ISSUED_AT_UTC.AddSeconds(60),
                CancellationToken.None))
            .Callback<Guid, Guid, AuthenticationChallenge, DateTime, DateTime, CancellationToken>((_, _, created, _, _, _) => replacement = created)
            .ReturnsAsync(true);
        fixture.EmailService.Setup(email => email.SendOtpAsync(user.Email, OTP_CODE, CancellationToken.None)).Returns(Task.CompletedTask);
        fixture.ChallengeRepository
            .Setup(repository => repository.TryActivateAsync(USER_ID, It.IsAny<Guid>(), ISSUED_AT_UTC.AddSeconds(60), CancellationToken.None))
            .ReturnsAsync(true);

        OtpChallengeResponse response = await fixture.CreateService().ResendAsync(new ResendOtpRequest(challenge.Id));

        response.ChallengeId.Should().Be(replacement!.Id);
        replacement.CodeDigest.Should().Be("replacement-digest");
        fixture.EmailService.Verify(email => email.SendOtpAsync(user.Email, OTP_CODE, CancellationToken.None), Times.Once);
        fixture.ChallengeRepository.Verify(repository => repository.TryActivateAsync(USER_ID, replacement.Id, ISSUED_AT_UTC.AddSeconds(60), CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task ResendAsync_ShouldInvalidateReplacementWhenDeliveryFails()
    {
        AuthenticationChallenge challenge = CreateActiveChallenge();
        User user = CreateUser();
        OtpVerificationServiceFixture fixture = new(ISSUED_AT_UTC.AddSeconds(60));
        AuthenticationChallenge? replacement = null;
        fixture.ChallengeRepository
            .Setup(repository => repository.GetByIdAsync(challenge.Id, CancellationToken.None))
            .ReturnsAsync(challenge);
        fixture.UserRepository.Setup(repository => repository.GetActiveByIdAsync(USER_ID, CancellationToken.None)).ReturnsAsync(user);
        fixture.OtpGenerator.Setup(generator => generator.GenerateCode()).Returns(OTP_CODE);
        fixture.OtpProtector.Setup(protector => protector.ComputeDigest(OTP_CODE)).Returns("replacement-digest");
        fixture.ChallengeRepository
            .Setup(repository => repository.ReplacePendingAsync(
                USER_ID,
                challenge.Id,
                It.IsAny<AuthenticationChallenge>(),
                ISSUED_AT_UTC.AddSeconds(60),
                ISSUED_AT_UTC.AddSeconds(60),
                CancellationToken.None))
            .Callback<Guid, Guid, AuthenticationChallenge, DateTime, DateTime, CancellationToken>((_, _, created, _, _, _) => replacement = created)
            .ReturnsAsync(true);
        fixture.EmailService.Setup(email => email.SendOtpAsync(user.Email, OTP_CODE, CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("SMTP unavailable"));
        fixture.ChallengeRepository
            .Setup(repository => repository.InvalidateAsync(USER_ID, It.IsAny<Guid>(), ISSUED_AT_UTC.AddSeconds(60), CancellationToken.None))
            .ReturnsAsync(true);

        Func<Task> resend = () => fixture.CreateService().ResendAsync(new ResendOtpRequest(challenge.Id));

        await resend.Should().ThrowAsync<OtpDeliveryFailedException>();
        fixture.ChallengeRepository.Verify(repository => repository.InvalidateAsync(
            USER_ID, replacement!.Id, ISSUED_AT_UTC.AddSeconds(60), CancellationToken.None), Times.Once);
        fixture.ChallengeRepository.Verify(repository => repository.TryActivateAsync(
            It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static AuthenticationChallenge CreateActiveChallenge()
    {
        AuthenticationChallenge challenge = AuthenticationChallenge.Create(
            Guid.NewGuid(), USER_ID, "digest", ISSUED_AT_UTC, ISSUED_AT_UTC.AddMinutes(15));
        challenge.TryActivate(ISSUED_AT_UTC.AddSeconds(1).AddTicks(-1)).Should().BeTrue();
        return challenge;
    }

    private static User CreateUser()
    {
        return new User(USER_ID, "person@example.com", "hash", "Example Person", ORGANIZATION_ID,
            UserRole.Manager, AccountType.Personal);
    }

    private sealed class OtpVerificationServiceFixture(DateTime? nowUtc = null)
    {
        private readonly DateTime _nowUtc = nowUtc ?? NOW_UTC;

        public Mock<IAuthenticationChallengeRepository> ChallengeRepository { get; } = new();
        public Mock<IUserAuthenticationRepository> UserRepository { get; } = new();
        public Mock<IOtpCodeGenerator> OtpGenerator { get; } = new();
        public Mock<IOtpCodeProtector> OtpProtector { get; } = new();
        public Mock<IEmailService> EmailService { get; } = new();
        public Mock<IJwtTokenService> JwtTokenService { get; } = new();

        public OtpVerificationService CreateService()
        {
            return new OtpVerificationService(
                ChallengeRepository.Object,
                UserRepository.Object,
                OtpGenerator.Object,
                OtpProtector.Object,
                EmailService.Object,
                JwtTokenService.Object,
                new VerifyOtpRequestValidator(),
                new ResendOtpRequestValidator(),
                new FixedTimeProvider(_nowUtc),
                Mock.Of<ILogger<OtpVerificationService>>());
        }
    }

    private sealed class FixedTimeProvider(DateTime nowUtc) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return new DateTimeOffset(nowUtc);
        }
    }
}