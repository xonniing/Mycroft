using FluentAssertions;
using FluentValidation;
using Moq;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Services.Tasks;
using Mycroft.Server.Application.Validators.Tasks;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Tasks;

public sealed class TaskTrashServiceTests
{
    private readonly Mock<ITaskTrashRepository> taskTrashRepository = new();
    private readonly Mock<ITaskTrashReadRepository> taskTrashReadRepository = new();

    [Fact]
    public async Task GetRestorableTasksAsync_ShouldUseAuthenticatedOrganization()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        IReadOnlyList<TrashTaskResponse> expected =
        [
            new TrashTaskResponse(Guid.NewGuid(), "Task title", DateTime.UtcNow)
        ];
        taskTrashReadRepository
            .Setup(repository => repository.GetRestorableTasksAsync(
                organizationId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        TaskTrashService service = CreateService(userId, organizationId, UserRole.Employee);

        IReadOnlyList<TrashTaskResponse> result = await service.GetRestorableTasksAsync();

        result.Should().BeSameAs(expected);
        taskTrashReadRepository.Verify(repository => repository.GetRestorableTasksAsync(
            organizationId,
            It.Is<DateTime>(currentTime => currentTime.Kind == DateTimeKind.Utc),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(UserRole.Manager)]
    [InlineData(UserRole.Admin)]
    public async Task DeleteAsync_ShouldAllowManagerOrAdminToDeleteAnotherUsersTask(UserRole role)
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        WorkspaceTask task = CreateTask(Guid.NewGuid(), organizationId);
        SetupTask(task, organizationId);
        TaskTrashService service = CreateService(userId, organizationId, role);

        await service.DeleteAsync(new TrashTaskRequest(task.Id));

        task.IsDeleted.Should().BeTrue();
        taskTrashRepository.Verify(repository => repository.UpdateAsync(
            task,
            userId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldAllowTaskCreator()
    {
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        WorkspaceTask task = CreateTask(userId, organizationId);
        SetupTask(task, organizationId);
        TaskTrashService service = CreateService(userId, organizationId, UserRole.Employee);

        await service.DeleteAsync(new TrashTaskRequest(task.Id));

        task.IsDeleted.Should().BeTrue();
        taskTrashRepository.Verify(repository => repository.UpdateAsync(
            task,
            userId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRejectOtherEmployeeWithoutPersisting()
    {
        Guid organizationId = Guid.NewGuid();
        WorkspaceTask task = CreateTask(Guid.NewGuid(), organizationId);
        SetupTask(task, organizationId);
        TaskTrashService service = CreateService(Guid.NewGuid(), organizationId, UserRole.Employee);

        Func<Task> delete = () => service.DeleteAsync(new TrashTaskRequest(task.Id));

        await delete.Should().ThrowAsync<UnauthorizedAccessException>();
        task.IsDeleted.Should().BeFalse();
        taskTrashRepository.Verify(repository => repository.UpdateAsync(
            It.IsAny<WorkspaceTask>(),
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RestoreAsync_ShouldThrowUnauthorizedAccessExceptionForAnotherUsersTask()
    {
        Guid organizationId = Guid.NewGuid();
        WorkspaceTask task = CreateTask(Guid.NewGuid(), organizationId);
        task.MarkAsDeleted();
        SetupTask(task, organizationId);
        TaskTrashService service = CreateService(Guid.NewGuid(), organizationId, UserRole.Manager);

        Func<Task> restore = () => service.RestoreAsync(new TrashTaskRequest(task.Id));

        await restore.Should().ThrowAsync<UnauthorizedAccessException>();
        task.IsDeleted.Should().BeTrue();
        task.DeletedAt.Should().NotBeNull();
        taskTrashRepository.Verify(repository => repository.UpdateAsync(
            It.IsAny<WorkspaceTask>(),
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RestoreAsync_ShouldRestoreCreatorTaskAndPersistActor()
    {
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        WorkspaceTask task = CreateTask(userId, organizationId);
        task.MarkAsDeleted();
        SetupTask(task, organizationId);
        TaskTrashService service = CreateService(userId, organizationId, UserRole.Employee);

        await service.RestoreAsync(new TrashTaskRequest(task.Id));

        task.IsDeleted.Should().BeFalse();
        task.DeletedAt.Should().BeNull();
        taskTrashRepository.Verify(repository => repository.UpdateAsync(
            task,
            userId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RestoreAsync_ShouldTranslateDomainRuleToApplicationConflict()
    {
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        WorkspaceTask task = CreateTask(userId, organizationId);
        SetupTask(task, organizationId);
        TaskTrashService service = CreateService(userId, organizationId, UserRole.Employee);

        Func<Task> restore = () => service.RestoreAsync(new TrashTaskRequest(task.Id));

        await restore.Should().ThrowAsync<TaskRestorationConflictException>();
        taskTrashRepository.Verify(repository => repository.UpdateAsync(
            It.IsAny<WorkspaceTask>(),
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRejectEmptyTaskIdBeforeRepositoryAccess()
    {
        TaskTrashService service = CreateService(Guid.NewGuid(), Guid.NewGuid(), UserRole.Employee);

        Func<Task> delete = () => service.DeleteAsync(new TrashTaskRequest(Guid.Empty));

        await delete.Should().ThrowAsync<ValidationException>();
        taskTrashRepository.Verify(repository => repository.GetByIdAsync(
            It.IsAny<Guid>(),
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    private TaskTrashService CreateService(Guid userId, Guid organizationId, UserRole role)
    {
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        currentUser.SetupGet(user => user.Role).Returns(role);

        return new TaskTrashService(
            taskTrashRepository.Object,
            taskTrashReadRepository.Object,
            currentUser.Object,
            new TaskTrashRequestValidator());
    }

    private void SetupTask(WorkspaceTask task, Guid organizationId)
    {
        taskTrashRepository
            .Setup(repository => repository.GetByIdAsync(
                task.Id,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);
    }

    private static WorkspaceTask CreateTask(Guid createdById, Guid organizationId)
    {
        return new WorkspaceTask
        {
            Id = Guid.NewGuid(),
            CreatedById = createdById,
            OrganizationId = organizationId
        };
    }
}