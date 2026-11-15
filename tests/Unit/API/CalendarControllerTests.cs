using System.Reflection;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mycroft.Server.Application.Contracts.Calendar;
using Mycroft.Server.Application.Services.Calendar;
using Mycroft.Server.Controllers;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class CalendarControllerTests
{
    [Fact]
    public async Task GetTasksAsync_ShouldReturnOkAndDelegateRequestAndCancellation()
    {
        CalendarTasksRequest request = new()
        {
            StartDate = new DateTime(2026, 11, 16),
            EndDate = new DateTime(2026, 11, 22)
        };
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        IReadOnlyList<CalendarTaskResponse> tasks = [];
        Mock<ICalendarService> service = new();
        service.Setup(item => item.GetTasksAsync(request, cancellationToken)).ReturnsAsync(tasks);
        CalendarController controller = new(service.Object);

        ActionResult<IReadOnlyList<CalendarTaskResponse>> result = await controller.GetTasksAsync(request, cancellationToken);

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeSameAs(tasks);
        service.Verify(item => item.GetTasksAsync(request, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task GetTasksAsync_ShouldReturnBadRequest_WhenServiceRejectsRequest()
    {
        CalendarTasksRequest request = new();
        Mock<ICalendarService> service = new();
        service.Setup(item => item.GetTasksAsync(request, CancellationToken.None))
            .ThrowsAsync(new ValidationException([new ValidationFailure("StartDate", "Start date is required.")]));
        CalendarController controller = new(service.Object);

        ActionResult<IReadOnlyList<CalendarTaskResponse>> result = await controller.GetTasksAsync(
            request,
            CancellationToken.None);

        result.Result.Should().BeOfType<BadRequestObjectResult>()
            .Which.StatusCode.Should().Be(400);
    }

    [Fact]
    public void Controller_ShouldRequireAuthentication()
    {
        typeof(CalendarController).GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
        typeof(CalendarController)
            .GetMethod(nameof(CalendarController.GetTasksAsync))!
            .GetCustomAttributes<ProducesResponseTypeAttribute>()
            .Should().Contain(attribute => attribute.StatusCode == 401);
    }
}