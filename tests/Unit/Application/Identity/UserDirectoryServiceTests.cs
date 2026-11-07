using FluentAssertions;
using Moq;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Application.Services.Identity;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Identity;

public sealed class UserDirectoryServiceTests
{
    [Fact]
    public async Task SearchAsync_ShouldTrimSearchAndUseAuthenticatedOrganizationAndFixedPageSize()
    {
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        UserDirectoryItemResponse item = new(userId, "Ada Lovelace");
        Mock<IUserDirectoryReadRepository> repository = new();
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        repository.Setup(repository => repository.SearchAsync(
                "Ada",
                2,
                20,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<UserDirectoryItemResponse>)[item], 21));
        UserDirectoryService service = new(repository.Object, currentUser.Object);

        UserDirectorySearchResponse response = await service.SearchAsync(
            new UserDirectorySearchRequest("  Ada  ", 2));

        response.Should().BeEquivalentTo(new UserDirectorySearchResponse([item], 2, 20, 21));
        repository.Verify(repository => repository.SearchAsync(
            "Ada",
            2,
            20,
            organizationId,
            It.IsAny<CancellationToken>()), Times.Once);
        repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SearchAsync_ShouldReturnAnEmptyPageWithoutSearching(string? search)
    {
        Mock<IUserDirectoryReadRepository> repository = new();
        Mock<ICurrentUser> currentUser = new();
        UserDirectoryService service = new(repository.Object, currentUser.Object);

        UserDirectorySearchResponse response = await service.SearchAsync(
            new UserDirectorySearchRequest(search, 0));

        response.Should().BeEquivalentTo(new UserDirectorySearchResponse([], 1, 20, 0));
        repository.VerifyNoOtherCalls();
        currentUser.VerifyGet(user => user.OrganizationId, Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldResolveOnlyWithinAuthenticatedOrganization()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        Mock<IUserDirectoryReadRepository> repository = new();
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        repository.Setup(repository => repository.GetByIdAsync(
                userId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDirectoryItemResponse?)null);
        UserDirectoryService service = new(repository.Object, currentUser.Object);

        UserDirectoryItemResponse? response = await service.GetByIdAsync(userId);

        response.Should().BeNull();
        repository.Verify(repository => repository.GetByIdAsync(
            userId,
            organizationId,
            It.IsAny<CancellationToken>()), Times.Once);
        repository.VerifyNoOtherCalls();
    }
}