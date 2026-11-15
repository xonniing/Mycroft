using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Tasks;
using Mycroft.Server.Controllers;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class TasksControllerTests
{
    private const string ARCHIVED_PROJECT_MESSAGE = "Este proyecto está archivado y no admite modificaciones";

    [Fact]
    public async Task ChangeTaskStatusAsync_ShouldReturnConflictWithExactDetail_WhenProjectIsArchived()
    {
        Guid taskId = Guid.NewGuid();
        ChangeTaskStatusRequest request = new() { NewStatus = WorkspaceTaskStatus.InProgress };
        Mock<ITaskStatusService> taskStatusService = new();
        taskStatusService.Setup(service => service.ChangeStatusAsync(taskId, request, CancellationToken.None))
            .ThrowsAsync(new TaskProjectArchivedException());
        TasksController controller = CreateController(taskStatusService: taskStatusService);

        IActionResult result = await controller.ChangeTaskStatusAsync(taskId, request, CancellationToken.None);

        ConflictObjectResult conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflict.Value.Should().BeOfType<ProblemDetails>()
            .Which.Detail.Should().Be(ARCHIVED_PROJECT_MESSAGE);
    }

    [Fact]
    public async Task UpdateTaskAsync_ShouldReturnConflictWithExactDetail_WhenProjectIsArchived()
    {
        Guid taskId = Guid.NewGuid();
        UpdateTaskRequest request = new() { Title = "Updated title" };
        Mock<ITaskService> taskService = new();
        taskService.Setup(service => service.UpdateTaskAsync(taskId, request, CancellationToken.None))
            .ThrowsAsync(new TaskProjectArchivedException());
        TasksController controller = CreateController(taskService: taskService);

        IActionResult result = await controller.UpdateTaskAsync(taskId, request, CancellationToken.None);

        ConflictObjectResult conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflict.Value.Should().BeOfType<ProblemDetails>()
            .Which.Detail.Should().Be(ARCHIVED_PROJECT_MESSAGE);
    }

    private static TasksController CreateController(
        Mock<ITaskService>? taskService = null,
        Mock<ITaskStatusService>? taskStatusService = null)
    {
        return new TasksController(
            taskService?.Object ?? Mock.Of<ITaskService>(),
            taskStatusService?.Object ?? Mock.Of<ITaskStatusService>(),
            Mock.Of<ITaskHistoryService>());
    }
}