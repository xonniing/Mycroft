using FluentAssertions;
using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Validators.CoreTracking;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;
using Moq;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.CoreTracking;

public sealed class TimeTrackingServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldConvertConfiguredWallTimeAndUseAuthenticatedUserAndOrganization()
    {
        Guid taskId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        TimeZoneInfo timeZone = TimeZoneInfo.CreateCustomTimeZone(
            "TestPlusTwo",
            TimeSpan.FromHours(2),
            "Test plus two",
            "Test plus two");
        DateTime localStartTime = DateTime.SpecifyKind(
            DateTime.UtcNow.Date.AddDays(-1).AddHours(10),
            DateTimeKind.Unspecified);
        DateTime localEndTime = localStartTime.AddHours(1);
        DateTime expectedStartUtc = TimeZoneInfo.ConvertTimeToUtc(localStartTime, timeZone);
        DateTime expectedEndUtc = TimeZoneInfo.ConvertTimeToUtc(localEndTime, timeZone);
        TimeEntry? savedEntry = null;
        Mock<ITimeEntryRepository> timeEntryRepository = new();
        timeEntryRepository.Setup(repository => repository.AddAsync(
                It.IsAny<TimeEntry>(),
                It.IsAny<DateOnly>(),
                It.IsAny<DateOnly>(),
                It.IsAny<CancellationToken>()))
            .Callback<TimeEntry, DateOnly, DateOnly, CancellationToken>((entry, _, _, _) => savedEntry = entry)
            .Returns(Task.CompletedTask);
        Mock<ITrackingTaskReadRepository> trackingTaskReadRepository = new();
        trackingTaskReadRepository.Setup(repository => repository.GetEligibleTaskAsync(
                taskId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TrackingTaskDto(taskId, "Eligible task", "InProgress"));
        Mock<ITimeZoneProvider> timeZoneProvider = new();
        timeZoneProvider.SetupGet(provider => provider.TimeZone).Returns(timeZone);
        timeZoneProvider.SetupGet(provider => provider.TimeZoneId).Returns(timeZone.Id);
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        TimeTrackingService service = new(
            timeEntryRepository.Object,
            trackingTaskReadRepository.Object,
            timeZoneProvider.Object,
            currentUser.Object,
            new CreateTimeEntryRequestValidator());

        TimeEntryDto result = await service.CreateAsync(new CreateTimeEntryRequest(taskId, localStartTime, localEndTime));

        result.StartTime.Should().Be(expectedStartUtc);
        result.EndTime.Should().Be(expectedEndUtc);
        savedEntry.Should().NotBeNull();
        savedEntry!.UserId.Should().Be(userId);
        savedEntry.OrganizationId.Should().Be(organizationId);
        trackingTaskReadRepository.Verify(repository => repository.GetEligibleTaskAsync(
            taskId,
            organizationId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(3, 8, 2, 30)]
    [InlineData(11, 1, 1, 30)]
    public async Task CreateAsync_ShouldRejectInvalidOrAmbiguousWallTime(int month, int day, int hour, int minute)
    {
        Guid taskId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        DateTime invalidStartTime = DateTime.SpecifyKind(
            new DateTime(2026, month, day, hour, minute, 0),
            DateTimeKind.Unspecified);
        Mock<ITimeEntryRepository> timeEntryRepository = new();
        Mock<ITrackingTaskReadRepository> trackingTaskReadRepository = new();
        trackingTaskReadRepository.Setup(repository => repository.GetEligibleTaskAsync(
                taskId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TrackingTaskDto(taskId, "Eligible task", "InProgress"));
        Mock<ITimeZoneProvider> timeZoneProvider = new();
        timeZoneProvider.SetupGet(provider => provider.TimeZone).Returns(CreateDaylightSavingTimeZone());
        timeZoneProvider.SetupGet(provider => provider.TimeZoneId).Returns("Test/Pacific");
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.UserId).Returns(Guid.NewGuid());
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        TimeTrackingService service = new(
            timeEntryRepository.Object,
            trackingTaskReadRepository.Object,
            timeZoneProvider.Object,
            currentUser.Object,
            new CreateTimeEntryRequestValidator());

        Func<Task> act = () => service.CreateAsync(new CreateTimeEntryRequest(
            taskId,
            invalidStartTime,
            invalidStartTime.AddHours(1)));

        await act.Should().ThrowAsync<ValidationException>();
        timeEntryRepository.Verify(repository => repository.AddAsync(
            It.IsAny<TimeEntry>(),
            It.IsAny<DateOnly>(),
            It.IsAny<DateOnly>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldExcludeFollowingDateWhenEndTimeIsExactlyAtMidnight()
    {
        Guid taskId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        DateTime localEndTime = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Unspecified);
        DateTime localStartTime = localEndTime.AddDays(-1).AddHours(23);
        DateOnly expectedLocalDate = DateOnly.FromDateTime(localStartTime);
        DateOnly actualLocalStartDate = default;
        DateOnly actualLocalEndDate = default;

        Mock<ITimeEntryRepository> timeEntryRepository = new();
        timeEntryRepository
            .Setup(repository => repository.AddAsync(
                It.IsAny<TimeEntry>(),
                It.IsAny<DateOnly>(),
                It.IsAny<DateOnly>(),
                It.IsAny<CancellationToken>()))
            .Callback<TimeEntry, DateOnly, DateOnly, CancellationToken>(
                (_, localStartDate, localEndDate, _) =>
                {
                    actualLocalStartDate = localStartDate;
                    actualLocalEndDate = localEndDate;
                })
            .Returns(Task.CompletedTask);

        Mock<ITrackingTaskReadRepository> trackingTaskReadRepository = new();
        trackingTaskReadRepository
            .Setup(repository => repository.GetEligibleTaskAsync(
                taskId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TrackingTaskDto(taskId, "Eligible task", "InProgress"));

        Mock<ITimeZoneProvider> timeZoneProvider = new();
        timeZoneProvider.SetupGet(provider => provider.TimeZoneId).Returns("UTC");
        timeZoneProvider.SetupGet(provider => provider.TimeZone).Returns(TimeZoneInfo.Utc);

        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);

        TimeTrackingService service = new(
            timeEntryRepository.Object,
            trackingTaskReadRepository.Object,
            timeZoneProvider.Object,
            currentUser.Object,
            new CreateTimeEntryRequestValidator());

        await service.CreateAsync(new CreateTimeEntryRequest(taskId, localStartTime, localEndTime));

        actualLocalStartDate.Should().Be(expectedLocalDate);
        actualLocalEndDate.Should().Be(expectedLocalDate);
        timeEntryRepository.Verify(repository => repository.AddAsync(
            It.IsAny<TimeEntry>(),
            expectedLocalDate,
            expectedLocalDate,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    private static TimeZoneInfo CreateDaylightSavingTimeZone()
    {
        TimeZoneInfo.TransitionTime daylightStart = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
            new DateTime(1, 1, 1, 2, 0, 0),
            3,
            2,
            DayOfWeek.Sunday);
        TimeZoneInfo.TransitionTime standardStart = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
            new DateTime(1, 1, 1, 2, 0, 0),
            11,
            1,
            DayOfWeek.Sunday);
        TimeZoneInfo.AdjustmentRule daylightRule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            new DateTime(2020, 1, 1),
            new DateTime(2030, 12, 31),
            TimeSpan.FromHours(1),
            daylightStart,
            standardStart);

        return TimeZoneInfo.CreateCustomTimeZone(
            "Test/Pacific",
            TimeSpan.FromHours(-8),
            "Test Pacific",
            "Test Standard",
            "Test Daylight",
            [daylightRule]);
    }
}