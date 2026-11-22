using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Controllers;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;
using Moq;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class UserAbsencesControllerTests
{
    [Fact]
    public async Task CreateAsync_ShouldReturnCreatedAbsence()
    {
        CreateUserAbsenceRequest request = new(
            new DateOnly(2026, 11, 23),
            new DateOnly(2026, 11, 25),
            AbsenceType.Vacation);
        UserAbsenceDto absence = new(Guid.NewGuid(), request.StartDate, request.EndDate, request.AbsenceType, DateTime.UtcNow);
        Mock<IUserAbsenceService> userAbsenceService = new();
        userAbsenceService.Setup(service => service.CreateAsync(request, CancellationToken.None)).ReturnsAsync(absence);
        UserAbsencesController controller = new(userAbsenceService.Object);

        ActionResult<UserAbsenceDto> result = await controller.CreateAsync(request, CancellationToken.None);

        result.Result.Should().BeOfType<CreatedResult>().Which.Value.Should().BeSameAs(absence);
    }

    [Fact]
    public async Task CreateAsync_ShouldMapOverlappingRangeToGenericBadRequest()
    {
        CreateUserAbsenceRequest request = new(
            new DateOnly(2026, 11, 23),
            new DateOnly(2026, 11, 25),
            AbsenceType.SickLeave);
        Mock<IUserAbsenceService> userAbsenceService = new();
        userAbsenceService.Setup(service => service.CreateAsync(request, CancellationToken.None))
            .ThrowsAsync(new DomainRuleException("Absence range overlaps an existing absence."));
        UserAbsencesController controller = new(userAbsenceService.Object);

        ActionResult<UserAbsenceDto> result = await controller.CreateAsync(request, CancellationToken.None);

        result.Result.Should().BeOfType<BadRequestResult>().Which.StatusCode.Should().Be(400);
    }

    [Fact]
    public void Controller_ShouldRequireAuthentication()
    {
        typeof(UserAbsencesController).GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Should().NotBeEmpty();
    }
}