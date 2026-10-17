using FluentAssertions;
using FluentValidation;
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

public sealed class AuthenticationServiceTests
{
    private static readonly DateTime NOW_UTC = new(2026, 10, 17, 12, 0, 0, DateTimeKind.Utc);
    private static readonly Guid USER_ID = Guid.NewGuid();
    private static readonly Guid ORGANIZATION_ID = Guid.NewGuid();

    [Fact]
    public async Task LoginAsync_ShouldCreateAndActivateOtpChallengeAfterValidCredentials()
    {
        LoginRequest request = new("person@example.com", "password");
        User user = CreateUser();
        using AuthenticationServiceFixture fixture = new();
        AuthenticationChallenge? createdChallenge = null;

        fixture.UserRepository
            .Setup(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken))
            .ReturnsAsync(user);
        fixture.PasswordVerifier.Setup(verifier => verifier.Verify(request.Password, user.PasswordHash)).Returns(true);
        fixture.OtpGenerator.Setup(generator => generator.GenerateCode()).Returns("001234");
        fixture.OtpProtector.Setup(protector => protector.ComputeDigest("001234")).Returns("digest");
        fixture.ChallengeRepository
            .Setup(repository => repository.CreatePendingReplacingCurrentAsync(
                It.IsAny<AuthenticationChallenge>(),
                NOW_UTC,
                fixture.CancellationToken))
            .Callback<AuthenticationChallenge, DateTime, CancellationToken>((challenge, _, _) => createdChallenge = challenge)
            .Returns(Task.CompletedTask);
        fixture.EmailService
            .Setup(email => email.SendOtpAsync(user.Email, "001234", fixture.CancellationToken))
            .Returns(Task.CompletedTask);
        fixture.ChallengeRepository
            .Setup(repository => repository.TryActivateAsync(
                USER_ID,
                It.IsAny<Guid>(),
                NOW_UTC,
                fixture.CancellationToken))
            .ReturnsAsync(true);

        OtpChallengeResponse response = await fixture.CreateService().LoginAsync(request, fixture.CancellationToken);

        response.ChallengeId.Should().Be(createdChallenge!.Id);
        createdChallenge.CodeDigest.Should().Be("digest");
        createdChallenge.ExpiresAtUtc.Should().Be(NOW_UTC.AddMinutes(15));
        fixture.ChallengeRepository.Verify(repository => repository.TryActivateAsync(
            USER_ID,
            createdChallenge.Id,
            NOW_UTC,
            fixture.CancellationToken), Times.Once);
        fixture.UserRepository.Verify(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ShouldRejectUnknownUserWithoutCheckingPassword()
    {
        LoginRequest request = new("missing@example.com", "password");
        using AuthenticationServiceFixture fixture = new();
        fixture.UserRepository
            .Setup(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken))
            .ReturnsAsync((User?)null);

        Func<Task> login = () => fixture.CreateService().LoginAsync(request, fixture.CancellationToken);

        await login.Should().ThrowAsync<AuthenticationRejectedException>();
        fixture.UserRepository.Verify(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken), Times.Once);
        fixture.PasswordVerifier.VerifyNoOtherCalls();
        fixture.ChallengeRepository.VerifyNoOtherCalls();
        fixture.EmailService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LoginAsync_ShouldRejectInvalidPassword()
    {
        LoginRequest request = new("person@example.com", "incorrect");
        User user = CreateUser();
        using AuthenticationServiceFixture fixture = new();
        fixture.UserRepository
            .Setup(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken))
            .ReturnsAsync(user);
        fixture.PasswordVerifier.Setup(verifier => verifier.Verify(request.Password, user.PasswordHash)).Returns(false);

        Func<Task> login = () => fixture.CreateService().LoginAsync(request, fixture.CancellationToken);

        await login.Should().ThrowAsync<AuthenticationRejectedException>();
        fixture.UserRepository.Verify(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken), Times.Once);
        fixture.ChallengeRepository.VerifyNoOtherCalls();
        fixture.EmailService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LoginAsync_ShouldInvalidateChallengeWhenEmailDeliveryFails()
    {
        LoginRequest request = new("person@example.com", "password");
        User user = CreateUser();
        using AuthenticationServiceFixture fixture = new();
        AuthenticationChallenge? createdChallenge = null;
        fixture.UserRepository
            .Setup(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken))
            .ReturnsAsync(user);
        fixture.PasswordVerifier.Setup(verifier => verifier.Verify(request.Password, user.PasswordHash)).Returns(true);
        fixture.OtpGenerator.Setup(generator => generator.GenerateCode()).Returns("123456");
        fixture.OtpProtector.Setup(protector => protector.ComputeDigest("123456")).Returns("digest");
        fixture.ChallengeRepository
            .Setup(repository => repository.CreatePendingReplacingCurrentAsync(
                It.IsAny<AuthenticationChallenge>(),
                NOW_UTC,
                fixture.CancellationToken))
            .Callback<AuthenticationChallenge, DateTime, CancellationToken>((challenge, _, _) => createdChallenge = challenge)
            .Returns(Task.CompletedTask);
        fixture.EmailService
            .Setup(email => email.SendOtpAsync(user.Email, "123456", fixture.CancellationToken))
            .ThrowsAsync(new InvalidOperationException("SMTP unavailable"));
        fixture.ChallengeRepository
            .Setup(repository => repository.InvalidateAsync(
                USER_ID,
                It.IsAny<Guid>(),
                NOW_UTC,
                CancellationToken.None))
            .ReturnsAsync(true);

        Func<Task> login = () => fixture.CreateService().LoginAsync(request, fixture.CancellationToken);

        await login.Should().ThrowAsync<OtpDeliveryFailedException>();
        fixture.UserRepository.Verify(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken), Times.Once);
        fixture.ChallengeRepository.Verify(repository => repository.InvalidateAsync(
            USER_ID,
            createdChallenge!.Id,
            NOW_UTC,
            CancellationToken.None), Times.Once);
        fixture.ChallengeRepository.Verify(repository => repository.TryActivateAsync(
            It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldPropagateCancellationAndInvalidatePendingChallenge()
    {
        LoginRequest request = new("person@example.com", "password");
        User user = CreateUser();
        using AuthenticationServiceFixture fixture = new();
        CancellationTokenSource cancellationSource = new();
        AuthenticationChallenge? createdChallenge = null;
        fixture.UserRepository
            .Setup(repository => repository.GetActiveByEmailAsync(request.Email, cancellationSource.Token))
            .ReturnsAsync(user);
        fixture.PasswordVerifier.Setup(verifier => verifier.Verify(request.Password, user.PasswordHash)).Returns(true);
        fixture.OtpGenerator.Setup(generator => generator.GenerateCode()).Returns("123456");
        fixture.OtpProtector.Setup(protector => protector.ComputeDigest("123456")).Returns("digest");
        fixture.ChallengeRepository
            .Setup(repository => repository.CreatePendingReplacingCurrentAsync(
                It.IsAny<AuthenticationChallenge>(),
                NOW_UTC,
                cancellationSource.Token))
            .Callback<AuthenticationChallenge, DateTime, CancellationToken>((challenge, _, _) => createdChallenge = challenge)
            .Returns(Task.CompletedTask);
        fixture.EmailService
            .Setup(email => email.SendOtpAsync(user.Email, "123456", cancellationSource.Token))
            .ThrowsAsync(new OperationCanceledException(cancellationSource.Token));
        fixture.ChallengeRepository
            .Setup(repository => repository.InvalidateAsync(
                USER_ID,
                It.IsAny<Guid>(),
                NOW_UTC,
                CancellationToken.None))
            .ReturnsAsync(true);

        Func<Task> login = () => fixture.CreateService().LoginAsync(request, cancellationSource.Token);

        await login.Should().ThrowAsync<OperationCanceledException>();
        fixture.UserRepository.Verify(repository => repository.GetActiveByEmailAsync(request.Email, cancellationSource.Token), Times.Once);
        fixture.ChallengeRepository.Verify(repository => repository.InvalidateAsync(
            USER_ID,
            createdChallenge!.Id,
            NOW_UTC,
            CancellationToken.None), Times.Once);
    }

    private static User CreateUser()
    {
        return new User(USER_ID, "person@example.com", "hash", "Example Person", ORGANIZATION_ID);
    }

    private sealed class AuthenticationServiceFixture : IDisposable
    {
        public CancellationToken CancellationToken { get; } = new CancellationTokenSource().Token;
        public Mock<IUserAuthenticationRepository> UserRepository { get; } = new();
        public Mock<IPasswordVerifier> PasswordVerifier { get; } = new();
        public Mock<IAuthenticationChallengeRepository> ChallengeRepository { get; } = new();
        public Mock<IOtpCodeGenerator> OtpGenerator { get; } = new();
        public Mock<IOtpCodeProtector> OtpProtector { get; } = new();
        public Mock<IEmailService> EmailService { get; } = new();

        public AuthenticationService CreateService()
        {
            return new AuthenticationService(
                UserRepository.Object,
                PasswordVerifier.Object,
                ChallengeRepository.Object,
                OtpGenerator.Object,
                OtpProtector.Object,
                EmailService.Object,
                new LoginRequestValidator(),
                new FixedTimeProvider(NOW_UTC),
                Mock.Of<ILogger<AuthenticationService>>());
        }

        public void Dispose() { }
    }

    private sealed class FixedTimeProvider(DateTime nowUtc) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return new DateTimeOffset(nowUtc);
        }
    }
}