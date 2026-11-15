using FluentAssertions;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Services.Tasks;
using Mycroft.Server.Application.Validators.Tasks;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Moq;
using Task = System.Threading.Tasks.Task;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Tasks;

public sealed class TaskServiceDueDateTests
{
    private readonly Mock<ITaskRepository> taskRepository = new();
    private readonly Mock<ITaskReadRepository> taskReadRepository = new();
    private readonly Mock<IProjectReadRepository> projectReadRepository = new();
    private readonly Mock<ICurrentUser> currentUser = new();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CreateTaskAsync_ShouldPassNullableDueDateToRepository(bool includeDueDate)
    {
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        WorkspaceTask? addedTask = null;
        taskRepository
            .Setup(repository => repository.AddAsync(
                It.IsAny<WorkspaceTask>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .Callback<WorkspaceTask, string?, CancellationToken>((task, _, _) => addedTask = task)
            .ReturnsAsync(true);
        TaskService service = CreateService();
        DateTime? requestedDueDate = includeDueDate ? new DateTime(2026, 11, 15, 18, 30, 0) : null;

        await service.CreateTaskAsync(new CreateTaskRequest
        {
            Title = "Task title",
            Description = "Task description",
            EstimatedHours = 2,
            ProjectId = projectId,
            Status = WorkspaceTaskStatus.ToDo,
            DueDate = requestedDueDate
        });

        addedTask.Should().NotBeNull();
        addedTask!.DueDate.Should().Be(requestedDueDate?.Date);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdateTaskAsync_ShouldPassDueDateOrNullToRepository(bool clearDueDate)
    {
        Guid taskId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        DateTime currentDueDate = new(2026, 11, 14);
        DateTime? requestedDueDate = clearDueDate ? null : new DateTime(2026, 11, 15);
        DateTime expectedUpdatedAt = new(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.Role).Returns(UserRole.Employee);
        taskReadRepository
            .Setup(repository => repository.GetTaskForEditAsync(
                taskId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TaskForEditResponse(
                "Task title",
                "Task description",
                2,
                projectId,
                WorkspaceTaskStatus.ToDo,
                null,
                currentDueDate,
                expectedUpdatedAt,
                userId,
                true));
        taskRepository
            .Setup(repository => repository.UpdateAsync(
                taskId,
                organizationId,
                "Task title",
                "Task description",
                2,
                projectId,
                WorkspaceTaskStatus.ToDo,
                null,
                expectedUpdatedAt,
                userId,
                It.IsAny<CancellationToken>(),
                requestedDueDate))
            .ReturnsAsync(TaskUpdateResult.NoOp());
        TaskService service = CreateService();

        await service.UpdateTaskAsync(taskId, new UpdateTaskRequest
        {
            Title = "Task title",
            Description = "Task description",
            EstimatedHours = 2,
            ProjectId = projectId,
            Status = WorkspaceTaskStatus.ToDo,
            ExpectedUpdatedAt = expectedUpdatedAt,
            DueDate = requestedDueDate
        });

        taskRepository.Verify(repository => repository.UpdateAsync(
            taskId,
            organizationId,
            "Task title",
            "Task description",
            2,
            projectId,
            WorkspaceTaskStatus.ToDo,
            null,
            expectedUpdatedAt,
            userId,
            It.IsAny<CancellationToken>(),
            requestedDueDate), Times.Once);
    }

    [Fact]
    public async Task UpdateTaskAsync_ShouldRejectDueDateChange_WhenEmployeeIsNotAssignee()
    {
        Guid taskId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        Guid assigneeId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        DateTime currentDueDate = new(2026, 11, 14);
        DateTime requestedDueDate = new(2026, 11, 15);
        DateTime expectedUpdatedAt = new(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.Role).Returns(UserRole.Employee);
        taskReadRepository
            .Setup(repository => repository.GetTaskForEditAsync(taskId, organizationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TaskForEditResponse(
                "Task title",
                "Task description",
                2,
                projectId,
                WorkspaceTaskStatus.ToDo,
                null,
                currentDueDate,
                expectedUpdatedAt,
                assigneeId,
                false));
        TaskService service = CreateService();

        Func<Task> act = () => service.UpdateTaskAsync(taskId, new UpdateTaskRequest
        {
            Title = "Task title",
            Description = "Task description",
            EstimatedHours = 2,
            ProjectId = projectId,
            Status = WorkspaceTaskStatus.ToDo,
            ExpectedUpdatedAt = expectedUpdatedAt,
            DueDate = requestedDueDate
        });

        await act.Should().ThrowAsync<TaskDueDateForbiddenException>();
        taskRepository.Verify(repository => repository.UpdateAsync(
            It.IsAny<Guid>(),
            It.IsAny<Guid>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<Guid>(),
            It.IsAny<WorkspaceTaskStatus>(),
            It.IsAny<string?>(),
            It.IsAny<DateTime?>(),
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>(),
            It.IsAny<DateTime?>()), Times.Never);
    }

    [Fact]
    public async Task UpdateTaskAsync_ShouldAllowDueDateChange_WhenUserIsManager()
    {
        Guid taskId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        Guid assigneeId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        DateTime currentDueDate = new(2026, 11, 14);
        DateTime requestedDueDate = new(2026, 11, 15);
        DateTime expectedUpdatedAt = new(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.Role).Returns(UserRole.Manager);
        taskReadRepository
            .Setup(repository => repository.GetTaskForEditAsync(taskId, organizationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TaskForEditResponse(
                "Task title",
                "Task description",
                2,
                projectId,
                WorkspaceTaskStatus.ToDo,
                null,
                currentDueDate,
                expectedUpdatedAt,
                assigneeId,
                true));
        taskRepository
            .Setup(repository => repository.UpdateAsync(
                taskId,
                organizationId,
                "Task title",
                "Task description",
                2,
                projectId,
                WorkspaceTaskStatus.ToDo,
                null,
                expectedUpdatedAt,
                userId,
                It.IsAny<CancellationToken>(),
                requestedDueDate))
            .ReturnsAsync(TaskUpdateResult.NoOp());
        TaskService service = CreateService();

        await service.UpdateTaskAsync(taskId, new UpdateTaskRequest
        {
            Title = "Task title",
            Description = "Task description",
            EstimatedHours = 2,
            ProjectId = projectId,
            Status = WorkspaceTaskStatus.ToDo,
            ExpectedUpdatedAt = expectedUpdatedAt,
            DueDate = requestedDueDate
        });

        taskRepository.Verify(repository => repository.UpdateAsync(
            taskId,
            organizationId,
            "Task title",
            "Task description",
            2,
            projectId,
            WorkspaceTaskStatus.ToDo,
            null,
            expectedUpdatedAt,
            userId,
            It.IsAny<CancellationToken>(),
            requestedDueDate), Times.Once);
    }

    private TaskService CreateService()
    {
        return new TaskService(
            taskRepository.Object,
            taskReadRepository.Object,
            projectReadRepository.Object,
            currentUser.Object,
            new CreateTaskRequestValidator(),
            new TaskFilterRequestValidator(),
            new UpdateTaskRequestValidator());
    }
}