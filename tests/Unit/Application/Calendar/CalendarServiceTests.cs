using FluentAssertions;
using FluentValidation;
using Mycroft.Server.Application.Contracts.Calendar;
using Mycroft.Server.Application.Ports.Calendar;
using Mycroft.Server.Application.Services.Calendar;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Validators.Calendar;
using Mycroft.Server.Domain.Entities.Identity;
using Moq;
using Xunit;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.UnitTests.Application.Calendar;

public sealed class CalendarServiceTests
{
    [Fact]
    public async Task GetTasksAsync_ShouldRejectInvalidRangeWithoutReadingTasks()
    {
        Mock<ICalendarTaskReadRepository> repository = new();
        CalendarService service = CreateService(repository);
        CalendarTasksRequest request = new()
        {
            StartDate = new DateTime(2026, 11, 20),
            EndDate = new DateTime(2026, 11, 19)
        };

        Func<Task> act = () => service.GetTasksAsync(request);

        await act.Should().ThrowAsync<ValidationException>();
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetTasksAsync_ShouldPassAuthenticatedUserAsDefaultAssignee()
    {
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        CalendarTasksRequest request = CreateValidRequest();
        Mock<ICalendarTaskReadRepository> repository = new();
        repository.Setup(item => item.GetTasksAsync(
                request,
                organizationId,
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([CreateTask(userId)]);
        CalendarService service = CreateService(repository, organizationId, userId);

        IReadOnlyList<CalendarTaskResponse> result = await service.GetTasksAsync(request);

        result.Should().ContainSingle().Which.CanReschedule.Should().BeTrue();
        repository.Verify(item => item.GetTasksAsync(
            request,
            organizationId,
            userId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetTasksAsync_ShouldPreserveExplicitFiltersAndGrantManagerRescheduling()
    {
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        Guid assigneeId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        CalendarTasksRequest request = CreateValidRequest();
        request.Status = "Done";
        request.AssigneeId = assigneeId;
        request.ProjectId = projectId;
        Mock<ICalendarTaskReadRepository> repository = new();
        repository.Setup(item => item.GetTasksAsync(
                request,
                organizationId,
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([CreateTask(assigneeId)]);
        CalendarService service = CreateService(repository, organizationId, userId, UserRole.Manager);

        IReadOnlyList<CalendarTaskResponse> result = await service.GetTasksAsync(request);

        result.Should().ContainSingle().Which.CanReschedule.Should().BeTrue();
        repository.Verify(item => item.GetTasksAsync(
            request,
            organizationId,
            userId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    private static CalendarService CreateService(
        Mock<ICalendarTaskReadRepository> repository,
        Guid? organizationId = null,
        Guid? userId = null,
        UserRole role = UserRole.Employee)
    {
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId ?? Guid.NewGuid());
        currentUser.SetupGet(user => user.UserId).Returns(userId ?? Guid.NewGuid());
        currentUser.SetupGet(user => user.Role).Returns(role);
        return new CalendarService(repository.Object, currentUser.Object, new CalendarTasksRequestValidator());
    }

    private static CalendarTasksRequest CreateValidRequest()
    {
        return new CalendarTasksRequest
        {
            StartDate = new DateTime(2026, 11, 16),
            EndDate = new DateTime(2026, 11, 22)
        };
    }

    private static CalendarTaskResponse CreateTask(Guid? assigneeId)
    {
        return new CalendarTaskResponse(
            Guid.NewGuid(),
            "Task title",
            WorkspaceTaskStatus.Done,
            new DateTime(2026, 11, 18),
            null,
            assigneeId,
            false);
    }
}