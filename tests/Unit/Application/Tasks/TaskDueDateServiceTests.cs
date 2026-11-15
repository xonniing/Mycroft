using FluentAssertions;
using FluentValidation;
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
using Xunit;
using TaskUpdateOutcome = Mycroft.Server.Domain.Entities.Workspace.TaskUpdateOutcome;

namespace Mycroft.Server.UnitTests.Application.Tasks;

public sealed class TaskDueDateServiceTests
{
    private readonly Mock<ITaskRepository> taskRepository = new();
    private readonly Mock<ITaskReadRepository> taskReadRepository = new();
    private readonly Mock<ICurrentUser> currentUser = new();
    private readonly Guid taskId = Guid.NewGuid();
    private readonly Guid organizationId = Guid.NewGuid();
    private readonly Guid userId = Guid.NewGuid();
    private readonly DateTime currentDueDate = new(2026, 11, 14, 16, 30, 0);
    private readonly DateTime expectedUpdatedAt = new(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task RescheduleAsync_ShouldAllowAssignedUser()
    {
        SetupCurrentUser(UserRole.Employee);
        SetupTaskContext(userId);
        taskRepository.Setup(repository => repository.RescheduleDueDateAsync(
                taskId,
                organizationId,
                It.IsAny<DateTime>(),
                expectedUpdatedAt,
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(TaskUpdateResult.NoOp());

        await CreateService().RescheduleAsync(taskId, CreateRequest());

        taskRepository.Verify(repository => repository.RescheduleDueDateAsync(
            taskId,
            organizationId,
            It.IsAny<DateTime>(),
            expectedUpdatedAt,
            userId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RescheduleAsync_ShouldAllowManagerForAnotherAssignee()
    {
        SetupCurrentUser(UserRole.Manager);
        SetupTaskContext(Guid.NewGuid());
        taskRepository.Setup(repository => repository.RescheduleDueDateAsync(
                taskId,
                organizationId,
                It.IsAny<DateTime>(),
                expectedUpdatedAt,
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(TaskUpdateResult.NoOp());

        await CreateService().RescheduleAsync(taskId, CreateRequest());

        taskRepository.Verify(repository => repository.RescheduleDueDateAsync(
            taskId,
            organizationId,
            It.IsAny<DateTime>(),
            expectedUpdatedAt,
            userId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RescheduleAsync_ShouldRejectUnassignedNonManagerWithoutWriting()
    {
        SetupCurrentUser(UserRole.Employee);
        SetupTaskContext(Guid.NewGuid());

        Func<Task> act = () => CreateService().RescheduleAsync(taskId, CreateRequest());

        await act.Should().ThrowAsync<TaskDueDateForbiddenException>();
        taskRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RescheduleAsync_ShouldMapRepositoryConflict()
    {
        SetupCurrentUser(UserRole.Employee);
        SetupTaskContext(userId);
        taskRepository.Setup(repository => repository.RescheduleDueDateAsync(
                taskId,
                organizationId,
                It.IsAny<DateTime>(),
                expectedUpdatedAt,
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(TaskUpdateResult.Conflict());

        Func<Task> act = () => CreateService().RescheduleAsync(taskId, CreateRequest());

        await act.Should().ThrowAsync<TaskEditConflictException>();
    }

    [Fact]
    public async Task RescheduleAsync_ShouldRejectInvalidRequestBeforeReadingTask()
    {
        SetupCurrentUser(UserRole.Employee);
        RescheduleTaskDueDateRequest request = new() { ExpectedUpdatedAt = expectedUpdatedAt };

        Func<Task> act = () => CreateService().RescheduleAsync(taskId, request);

        await act.Should().ThrowAsync<ValidationException>();
        taskReadRepository.VerifyNoOtherCalls();
        taskRepository.VerifyNoOtherCalls();
    }

    private TaskDueDateService CreateService()
    {
        return new TaskDueDateService(
            taskRepository.Object,
            taskReadRepository.Object,
            currentUser.Object,
            new RescheduleTaskDueDateRequestValidator());
    }

    private void SetupCurrentUser(UserRole role)
    {
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.Role).Returns(role);
    }

    private void SetupTaskContext(Guid? assigneeId)
    {
        taskReadRepository.Setup(repository => repository.GetTaskDueDateUpdateContextAsync(
                taskId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TaskDueDateUpdateContext(assigneeId, currentDueDate, expectedUpdatedAt));
    }

    private RescheduleTaskDueDateRequest CreateRequest()
    {
        return new RescheduleTaskDueDateRequest
        {
            DueDate = new DateTime(2026, 11, 18),
            ExpectedUpdatedAt = expectedUpdatedAt
        };
    }
}