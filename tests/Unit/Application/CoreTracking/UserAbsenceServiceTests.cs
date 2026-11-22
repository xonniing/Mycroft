using FluentAssertions;
using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Validators.CoreTracking;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;
using Moq;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.CoreTracking;

public sealed class UserAbsenceServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistInclusiveRangeForAuthenticatedUser()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        DateOnly startDate = new(2026, 11, 23);
        DateOnly endDate = new(2026, 11, 25);
        UserAbsence? savedAbsence = null;
        Mock<IUserAbsenceRepository> repository = new();
        repository.Setup(item => item.AddAsync(It.IsAny<UserAbsence>(), It.IsAny<CancellationToken>()))
            .Callback<UserAbsence, CancellationToken>((absence, _) => savedAbsence = absence)
            .Returns(Task.CompletedTask);
        UserAbsenceService service = CreateService(repository, userId, organizationId);

        UserAbsenceDto result = await service.CreateAsync(
            new CreateUserAbsenceRequest(startDate, endDate, AbsenceType.Vacation));

        savedAbsence.Should().NotBeNull();
        savedAbsence!.UserId.Should().Be(userId);
        savedAbsence.OrganizationId.Should().Be(organizationId);
        savedAbsence.StartDate.Should().Be(startDate);
        savedAbsence.EndDate.Should().Be(endDate);
        result.AbsenceType.Should().Be(AbsenceType.Vacation);
        repository.Verify(item => item.AddAsync(savedAbsence, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectInvalidRangeBeforePersisting()
    {
        Mock<IUserAbsenceRepository> repository = new();
        UserAbsenceService service = CreateService(repository, Guid.NewGuid(), Guid.NewGuid());
        CreateUserAbsenceRequest request = new(
            new DateOnly(2026, 11, 25),
            new DateOnly(2026, 11, 23),
            AbsenceType.SickLeave);

        Func<Task> act = () => service.CreateAsync(request);

        await act.Should().ThrowAsync<ArgumentException>();
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_ShouldPropagateOverlappingRangeConflict()
    {
        Mock<IUserAbsenceRepository> repository = new();
        repository.Setup(item => item.AddAsync(It.IsAny<UserAbsence>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DomainRuleException("Absence range overlaps an existing absence."));
        UserAbsenceService service = CreateService(repository, Guid.NewGuid(), Guid.NewGuid());
        CreateUserAbsenceRequest request = new(
            new DateOnly(2026, 11, 23),
            new DateOnly(2026, 11, 25),
            AbsenceType.SickLeave);

        Func<Task> act = () => service.CreateAsync(request);

        await act.Should().ThrowAsync<DomainRuleException>();
        repository.Verify(item => item.AddAsync(It.IsAny<UserAbsence>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static UserAbsenceService CreateService(
        Mock<IUserAbsenceRepository> repository,
        Guid userId,
        Guid organizationId)
    {
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        return new UserAbsenceService(
            repository.Object,
            currentUser.Object,
            new CreateUserAbsenceRequestValidator());
    }
}