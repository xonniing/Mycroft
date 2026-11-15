using System.Reflection;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Tasks;
using Mycroft.Server.Controllers;
using Xunit;
using Task = System.Threading.Tasks.Task;

namespace Mycroft.Server.UnitTests.API;

public sealed class TaskDueDateControllerTests
{
    [Fact]
    public async Task RescheduleTaskDueDateAsync_ShouldReturnNoContentAndDelegate()
    {
        Guid taskId = Guid.NewGuid();
        RescheduleTaskDueDateRequest request = new()
        {
            DueDate = new DateTime(2026, 11, 19),
            ExpectedUpdatedAt = new DateTime(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc)
        };
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ITaskDueDateService> service = new();
        TasksController controller = CreateController(service);

        IActionResult result = await controller.RescheduleTaskDueDateAsync(taskId, request, cancellationToken);

        result.Should().BeOfType<NoContentResult>();
        service.Verify(item => item.RescheduleAsync(taskId, request, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task RescheduleTaskDueDateAsync_ShouldReturnBadRequest_WhenRequestIsInvalid()
    {
        Mock<ITaskDueDateService> service = new();
        service.Setup(item => item.RescheduleAsync(It.IsAny<Guid>(), It.IsAny<RescheduleTaskDueDateRequest>(), CancellationToken.None))
            .ThrowsAsync(new ValidationException([new ValidationFailure("DueDate", "Due date is required.")]));
        TasksController controller = CreateController(service);

        IActionResult result = await controller.RescheduleTaskDueDateAsync(
            Guid.NewGuid(),
            new RescheduleTaskDueDateRequest(),
            CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task RescheduleTaskDueDateAsync_ShouldReturnForbidden_WhenUserIsNotAuthorized()
    {
        Mock<ITaskDueDateService> service = new();
        service.Setup(item => item.RescheduleAsync(It.IsAny<Guid>(), It.IsAny<RescheduleTaskDueDateRequest>(), CancellationToken.None))
            .ThrowsAsync(new TaskDueDateForbiddenException());
        TasksController controller = CreateController(service);

        IActionResult result = await controller.RescheduleTaskDueDateAsync(
            Guid.NewGuid(),
            new RescheduleTaskDueDateRequest(),
            CancellationToken.None);

        result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
    }

    [Fact]
    public async Task RescheduleTaskDueDateAsync_ShouldReturnNotFound_WhenTaskIsUnavailable()
    {
        Mock<ITaskDueDateService> service = new();
        service.Setup(item => item.RescheduleAsync(It.IsAny<Guid>(), It.IsAny<RescheduleTaskDueDateRequest>(), CancellationToken.None))
            .ThrowsAsync(new KeyNotFoundException());
        TasksController controller = CreateController(service);

        IActionResult result = await controller.RescheduleTaskDueDateAsync(
            Guid.NewGuid(),
            new RescheduleTaskDueDateRequest(),
            CancellationToken.None);

        result.Should().BeOfType<NotFoundResult>();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RescheduleTaskDueDateAsync_ShouldReturnConflict_WhenConcurrentOrArchived(bool archived)
    {
        Mock<ITaskDueDateService> service = new();
        service.Setup(item => item.RescheduleAsync(It.IsAny<Guid>(), It.IsAny<RescheduleTaskDueDateRequest>(), CancellationToken.None))
            .ThrowsAsync(archived ? new TaskProjectArchivedException() : new TaskEditConflictException());
        TasksController controller = CreateController(service);

        IActionResult result = await controller.RescheduleTaskDueDateAsync(
            Guid.NewGuid(),
            new RescheduleTaskDueDateRequest(),
            CancellationToken.None);

        result.Should().BeOfType<ConflictObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status409Conflict);
    }

    [Fact]
    public void Controller_ShouldRequireAuthentication()
    {
        typeof(TasksController).GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
        typeof(TasksController)
            .GetMethod(nameof(TasksController.RescheduleTaskDueDateAsync))!
            .GetCustomAttributes<ProducesResponseTypeAttribute>()
            .Should().Contain(attribute => attribute.StatusCode == 401);
    }

    private static TasksController CreateController(Mock<ITaskDueDateService> service)
    {
        return new TasksController(
            Mock.Of<ITaskService>(),
            Mock.Of<ITaskStatusService>(),
            Mock.Of<ITaskHistoryService>(),
            service.Object);
    }
}