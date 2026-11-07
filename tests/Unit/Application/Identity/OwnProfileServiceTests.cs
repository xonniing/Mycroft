using FluentAssertions;
using FluentValidation;
using Moq;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Validators.Identity;
using Mycroft.Server.Domain.Repositories;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Identity;

public sealed class OwnProfileServiceTests
{
    [Fact]
    public async Task GetOwnProfileAsync_ShouldReadOnlyTheAuthenticatedUserAndOrganization()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        OwnProfileResponse expectedProfile = new("Ada Lovelace", "ada@example.com");
        Mock<ICurrentUser> currentUser = CreateCurrentUser(userId, organizationId);
        Mock<IOwnProfileReadRepository> readRepository = new();
        readRepository.Setup(repository => repository.GetByIdAsync(
                userId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedProfile);
        Mock<IOwnProfileRepository> writeRepository = new();
        OwnProfileService service = CreateService(writeRepository, readRepository, currentUser);

        OwnProfileResponse result = await service.GetOwnProfileAsync();

        result.Should().Be(expectedProfile);
        readRepository.Verify(repository => repository.GetByIdAsync(
            userId,
            organizationId,
            It.IsAny<CancellationToken>()), Times.Once);
        currentUser.VerifyGet(user => user.UserId, Times.Once);
        currentUser.VerifyGet(user => user.OrganizationId, Times.Once);
        writeRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateOwnProfileAsync_ShouldWriteWithSessionIdentityAndReturnServerProfile()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        OwnProfileResponse expectedProfile = new("Grace Hopper", "grace@example.com");
        Mock<ICurrentUser> currentUser = CreateCurrentUser(userId, organizationId);
        Mock<IOwnProfileRepository> writeRepository = new();
        writeRepository.Setup(repository => repository.UpdateFullNameAsync(
                userId,
                organizationId,
                "Grace Hopper",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        Mock<IOwnProfileReadRepository> readRepository = new();
        readRepository.Setup(repository => repository.GetByIdAsync(
                userId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedProfile);
        OwnProfileService service = CreateService(writeRepository, readRepository, currentUser);

        OwnProfileResponse result = await service.UpdateOwnProfileAsync(new UpdateOwnProfileRequest("Grace Hopper"));

        result.Should().Be(expectedProfile);
        writeRepository.Verify(repository => repository.UpdateFullNameAsync(
            userId,
            organizationId,
            "Grace Hopper",
            It.IsAny<CancellationToken>()), Times.Once);
        readRepository.Verify(repository => repository.GetByIdAsync(
            userId,
            organizationId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UpdateOwnProfileAsync_ShouldRejectBlankNameBeforeAccessingRepositories(string fullName)
    {
        Mock<IOwnProfileRepository> writeRepository = new();
        Mock<IOwnProfileReadRepository> readRepository = new();
        Mock<ICurrentUser> currentUser = new();
        OwnProfileService service = CreateService(writeRepository, readRepository, currentUser);

        await Assert.ThrowsAsync<ValidationException>(
            () => service.UpdateOwnProfileAsync(new UpdateOwnProfileRequest(fullName)));

        writeRepository.VerifyNoOtherCalls();
        readRepository.VerifyNoOtherCalls();
        currentUser.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateOwnProfileAsync_ShouldRejectNamesAboveTheLimit()
    {
        Mock<IOwnProfileRepository> writeRepository = new();
        Mock<IOwnProfileReadRepository> readRepository = new();
        Mock<ICurrentUser> currentUser = new();
        OwnProfileService service = CreateService(writeRepository, readRepository, currentUser);

        await Assert.ThrowsAsync<ValidationException>(
            () => service.UpdateOwnProfileAsync(new UpdateOwnProfileRequest(new string('A', 151))));

        writeRepository.VerifyNoOtherCalls();
        readRepository.VerifyNoOtherCalls();
        currentUser.VerifyNoOtherCalls();
    }

    private static OwnProfileService CreateService(
        Mock<IOwnProfileRepository> writeRepository,
        Mock<IOwnProfileReadRepository> readRepository,
        Mock<ICurrentUser> currentUser)
    {
        return new OwnProfileService(
            writeRepository.Object,
            readRepository.Object,
            currentUser.Object,
            new UpdateOwnProfileRequestValidator());
    }

    private static Mock<ICurrentUser> CreateCurrentUser(Guid userId, Guid organizationId)
    {
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        return currentUser;
    }
}