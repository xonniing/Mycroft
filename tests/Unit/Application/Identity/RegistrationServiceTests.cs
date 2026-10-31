using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Validators.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Identity;

public sealed class RegistrationServiceTests
{
    [Fact]
    public async Task RegisterAsync_ShouldCreateActivePersonalAdminAndWorkspace()
    {
        RegisterRequest request = new("Example Person", "person@example.com", "ValidPass1!");
        RegistrationServiceFixture fixture = new();
        fixture.PasswordHasher.Setup(hasher => hasher.Hash(request.Password)).Returns("bcrypt-hash");
        fixture.UserRegistrationRepository
            .Setup(repository => repository.TryCreateAsync(
                It.IsAny<Organization>(),
                It.IsAny<User>(),
                CancellationToken.None))
            .Callback<Organization, User, CancellationToken>((organization, user, _) =>
            {
                fixture.Organization = organization;
                fixture.User = user;
            })
            .ReturnsAsync(true);

        await fixture.CreateService().RegisterAsync(request);

        fixture.Organization.Should().NotBeNull();
        fixture.Organization!.Name.Should().Be("Example Person's Workspace");
        fixture.Organization.IsPersonal.Should().BeTrue();
        fixture.Organization.DomainName.Should().BeNull();
        fixture.Organization.Name.Length.Should().BeLessThanOrEqualTo(100);
        fixture.User.Should().NotBeNull();
        fixture.User!.Email.Should().Be(request.Email);
        fixture.User.FullName.Should().Be(request.FullName);
        fixture.User.PasswordHash.Should().Be("bcrypt-hash");
        fixture.User.Role.Should().Be(UserRole.Admin);
        fixture.User.AccountType.Should().Be(AccountType.Personal);
        fixture.User.OrganizationId.Should().Be(fixture.Organization.Id);
        fixture.User.IsDeleted.Should().BeFalse();
        fixture.UserRegistrationRepository.Verify(repository => repository.TryCreateAsync(
            fixture.Organization,
            fixture.User,
            CancellationToken.None), Times.Once);
        fixture.PasswordHasher.Verify(hasher => hasher.Hash(request.Password), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldRejectActiveEmailWithoutReturningSuccess()
    {
        RegisterRequest request = new("Example Person", "person@example.com", "ValidPass1!");
        RegistrationServiceFixture fixture = new();
        fixture.PasswordHasher.Setup(hasher => hasher.Hash(request.Password)).Returns("bcrypt-hash");
        fixture.UserRegistrationRepository
            .Setup(repository => repository.TryCreateAsync(
                It.IsAny<Organization>(),
                It.IsAny<User>(),
                CancellationToken.None))
            .ReturnsAsync(false);

        Func<Task> register = () => fixture.CreateService().RegisterAsync(request);

        await register.Should()
            .ThrowAsync<RegistrationRejectedException>()
            .Where(exception => !exception.Message.Contains(request.Email));
        fixture.UserRegistrationRepository.Verify(repository => repository.TryCreateAsync(
            It.IsAny<Organization>(),
            It.IsAny<User>(),
            CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldPropagatePersistenceFailure()
    {
        RegisterRequest request = new("Example Person", "person@example.com", "ValidPass1!");
        RegistrationServiceFixture fixture = new();
        fixture.PasswordHasher.Setup(hasher => hasher.Hash(request.Password)).Returns("bcrypt-hash");
        fixture.UserRegistrationRepository
            .Setup(repository => repository.TryCreateAsync(
                It.IsAny<Organization>(),
                It.IsAny<User>(),
                CancellationToken.None))
            .ThrowsAsync(new DbUpdateException("Persistence failed."));

        Func<Task> register = () => fixture.CreateService().RegisterAsync(request);

        await register.Should().ThrowAsync<DbUpdateException>();
    }

    private sealed class RegistrationServiceFixture
    {
        public Mock<IUserRegistrationRepository> UserRegistrationRepository { get; } = new();
        public Mock<IPasswordHasher> PasswordHasher { get; } = new();
        public Organization? Organization { get; set; }
        public User? User { get; set; }

        public RegistrationService CreateService()
        {
            return new RegistrationService(
                UserRegistrationRepository.Object,
                PasswordHasher.Object,
                new RegisterRequestValidator());
        }
    }
}