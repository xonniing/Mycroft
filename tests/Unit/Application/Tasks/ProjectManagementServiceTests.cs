using FluentAssertions;
using FluentValidation;
using Moq;
using Mycroft.Server.Application.Contracts.Projects;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Services.Projects;
using Mycroft.Server.Application.Validators.Projects;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Task = System.Threading.Tasks.Task;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Tasks;

public sealed class ProjectManagementServiceTests
{
    private readonly Mock<IProjectRepository> projectRepository = new();
    private readonly Mock<IProjectReadRepository> projectReadRepository = new();
    private readonly Mock<ICurrentUser> currentUser = new();

    [Fact]
    public async Task CreateAsync_ShouldAssignServerIdOrganizationAndNoClient()
    {
        Guid organizationId = Guid.NewGuid();
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        Project? addedProject = null;
        projectRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .Callback<Project, CancellationToken>((project, _) => addedProject = project)
            .Returns(Task.CompletedTask);
        ProjectManagementService service = CreateService();

        Guid projectId = await service.CreateAsync(new CreateProjectRequest { Name = "  Project name  " });

        projectId.Should().NotBeEmpty();
        addedProject.Should().NotBeNull();
        addedProject!.Id.Should().Be(projectId);
        addedProject.Name.Should().Be("Project name");
        addedProject.OrganizationId.Should().Be(organizationId);
        addedProject.ClientId.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectInvalidNameBeforePersistence()
    {
        ProjectManagementService service = CreateService();

        Func<Task> create = () => service.CreateAsync(new CreateProjectRequest { Name = " " });

        await create.Should().ThrowAsync<ValidationException>();
        projectRepository.Verify(repository => repository.AddAsync(
            It.IsAny<Project>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateNameAsync_ShouldUseAuthenticatedOrganization()
    {
        Guid projectId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        projectRepository
            .Setup(repository => repository.UpdateNameAsync(
                projectId,
                organizationId,
                "Renamed project",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        ProjectManagementService service = CreateService();

        await service.UpdateNameAsync(projectId, new UpdateProjectRequest { Name = " Renamed project " });

        projectRepository.Verify(repository => repository.UpdateNameAsync(
            projectId,
            organizationId,
            "Renamed project",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateNameAsync_ShouldThrowWhenProjectIsUnavailableToOrganization()
    {
        projectRepository
            .Setup(repository => repository.UpdateNameAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        ProjectManagementService service = CreateService();

        Func<Task> update = () => service.UpdateNameAsync(
            Guid.NewGuid(),
            new UpdateProjectRequest { Name = "Renamed project" });

        await update.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_ShouldSoftDeleteWithinAuthenticatedOrganization()
    {
        Guid projectId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        projectRepository
            .Setup(repository => repository.SoftDeleteAsync(
                projectId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        ProjectManagementService service = CreateService();

        await service.DeleteAsync(projectId);

        projectRepository.Verify(repository => repository.SoftDeleteAsync(
            projectId,
            organizationId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    private ProjectManagementService CreateService()
    {
        return new ProjectManagementService(
            projectRepository.Object,
            projectReadRepository.Object,
            currentUser.Object,
            new CreateProjectRequestValidator(),
            new UpdateProjectRequestValidator());
    }
}