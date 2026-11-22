using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Controllers;
using Mycroft.Server.Domain.Repositories;
using Moq;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class TimeEntriesControllerTests
{
    [Fact]
    public async Task CreateAsync_ShouldReturnCreatedEntry()
    {
        CreateTimeEntryRequest request = new(Guid.NewGuid(), new DateTime(2026, 11, 20, 9, 0, 0), new DateTime(2026, 11, 20, 10, 0, 0));
        TimeEntryDto entry = new(Guid.NewGuid(), request.TaskId, DateTime.UtcNow.AddHours(-2), DateTime.UtcNow.AddHours(-1), 60, DateTime.UtcNow);
        Mock<ITimeTrackingService> timeTrackingService = new();
        timeTrackingService.Setup(service => service.CreateAsync(request, CancellationToken.None)).ReturnsAsync(entry);
        TimeEntriesController controller = new(timeTrackingService.Object, Mock.Of<IDailyTimeSummaryService>());

        ActionResult<TimeEntryDto> result = await controller.CreateAsync(request, CancellationToken.None);

        result.Result.Should().BeOfType<CreatedResult>().Which.Value.Should().BeSameAs(entry);
    }

    [Fact]
    public async Task CreateAsync_ShouldMapDomainConflictToConflictResponse()
    {
        CreateTimeEntryRequest request = new(Guid.NewGuid(), new DateTime(2026, 11, 20, 9, 0, 0), new DateTime(2026, 11, 20, 10, 0, 0));
        Mock<ITimeTrackingService> timeTrackingService = new();
        timeTrackingService.Setup(service => service.CreateAsync(request, CancellationToken.None))
            .ThrowsAsync(new DomainRuleException("Overlapping time entry."));
        TimeEntriesController controller = new(timeTrackingService.Object, Mock.Of<IDailyTimeSummaryService>());

        ActionResult<TimeEntryDto> result = await controller.CreateAsync(request, CancellationToken.None);

        ProblemDetails problem = result.Result.Should().BeOfType<ConflictObjectResult>()
            .Which.Value.Should().BeOfType<ProblemDetails>().Subject;
        problem.Status.Should().Be(409);
        problem.Detail.Should().Be("Conflicto de horario: Ya tienes una tarea en este rango");
    }

    [Fact]
    public async Task CreateAsync_ShouldMapValidationFailureToBadRequest()
    {
        CreateTimeEntryRequest request = new(Guid.NewGuid(), null, null);
        Mock<ITimeTrackingService> timeTrackingService = new();
        timeTrackingService.Setup(service => service.CreateAsync(request, CancellationToken.None))
            .ThrowsAsync(new ValidationException([new ValidationFailure("StartTime", "Start time is required.")]));
        TimeEntriesController controller = new(timeTrackingService.Object, Mock.Of<IDailyTimeSummaryService>());

        ActionResult<TimeEntryDto> result = await controller.CreateAsync(request, CancellationToken.None);

        result.Result.Should().BeOfType<BadRequestObjectResult>()
            .Which.Value.Should().BeOfType<ValidationProblemDetails>()
            .Which.Errors.Should().ContainKey("StartTime");
    }

    [Fact]
    public void Controller_ShouldRequireAuthentication()
    {
        typeof(TimeEntriesController).GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Should().NotBeEmpty();
    }
}