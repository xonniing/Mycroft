using FluentAssertions;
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
    private static readonly Guid USER_ID = Guid.NewGuid();
    private static readonly Guid ORGANIZATION_ID = Guid.NewGuid();

    [Fact]
    public async Task AuthenticateAsync_ShouldRejectUnknownUserWithoutCheckingPassword()
    {
        LoginRequest request = new("missing@example.com", "password");
        AuthenticationServiceFixture fixture = new();
        fixture.UserRepository
            .Setup(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken))
            .ReturnsAsync((User?)null);

        Func<Task> authenticate = () => fixture.CreateService().AuthenticateAsync(request, fixture.CancellationToken);

        await authenticate.Should().ThrowAsync<AuthenticationRejectedException>();
        fixture.UserRepository.Verify(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken), Times.Once);
        fixture.PasswordVerifier.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AuthenticateAsync_ShouldReturnAccessTokenFromIssuerForValidCredentials()
    {
        LoginRequest request = new("person@example.com", "password");
        User user = new(
            USER_ID,
            request.Email,
            "hash",
            "Example Person",
            ORGANIZATION_ID,
            UserRole.Manager,
            AccountType.Personal);
        AuthenticationServiceFixture fixture = new();
        fixture.UserRepository
            .Setup(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken))
            .ReturnsAsync(user);
        fixture.PasswordVerifier.Setup(verifier => verifier.Verify(request.Password, user.PasswordHash)).Returns(true);
        fixture.JwtTokenService
            .Setup(issuer => issuer.CreateAccessToken(user.Id, user.OrganizationId, user.Role, user.AccountType))
            .Returns("signed-access-token");

        AuthenticationResponse response = await fixture.CreateService().AuthenticateAsync(request, fixture.CancellationToken);

        response.AccessToken.Should().Be("signed-access-token");
        fixture.JwtTokenService.Verify(
            issuer => issuer.CreateAccessToken(user.Id, user.OrganizationId, user.Role, user.AccountType),
            Times.Once);
    }

    [Fact]
    public async Task AuthenticateAsync_ShouldRejectInvalidPasswordWithoutIssuingToken()
    {
        LoginRequest request = new("person@example.com", "incorrect");
        User user = CreateUser();
        AuthenticationServiceFixture fixture = new();
        fixture.UserRepository
            .Setup(repository => repository.GetActiveByEmailAsync(request.Email, fixture.CancellationToken))
            .ReturnsAsync(user);
        fixture.PasswordVerifier.Setup(verifier => verifier.Verify(request.Password, user.PasswordHash)).Returns(false);

        Func<Task> authenticate = () => fixture.CreateService().AuthenticateAsync(request, fixture.CancellationToken);

        await authenticate.Should().ThrowAsync<AuthenticationRejectedException>();
        fixture.JwtTokenService.Verify(
            issuer => issuer.CreateAccessToken(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<UserRole>(),
                It.IsAny<AccountType>()),
            Times.Never);
    }

    private static User CreateUser()
    {
        return new User(USER_ID, "person@example.com", "hash", "Example Person", ORGANIZATION_ID);
    }

    private sealed class AuthenticationServiceFixture
    {
        public CancellationToken CancellationToken { get; } = CancellationToken.None;
        public Mock<IUserAuthenticationRepository> UserRepository { get; } = new();
        public Mock<IPasswordVerifier> PasswordVerifier { get; } = new();
        public Mock<IJwtTokenService> JwtTokenService { get; } = new();

        public AuthenticationService CreateService()
        {
            return new AuthenticationService(
                UserRepository.Object,
                PasswordVerifier.Object,
                new LoginRequestValidator(),
                JwtTokenService.Object);
        }
    }
}