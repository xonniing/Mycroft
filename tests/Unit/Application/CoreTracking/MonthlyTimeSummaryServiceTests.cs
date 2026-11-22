using FluentAssertions;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Application.Services.Identity;
using Moq;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.CoreTracking;

public sealed class MonthlyTimeSummaryServiceTests
{
    [Fact]
    public async Task GetAsync_ShouldReturnAllDaysForPastMonthUsingAuthenticatedScope()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly monthStart = new DateOnly(today.Year, today.Month, 1).AddMonths(-1);
        DateOnly monthEnd = monthStart.AddMonths(1).AddDays(-1);
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        Mock<ITimeTrackingReadRepository> repository = CreateRepository();
        Mock<ICurrentUser> currentUser = CreateCurrentUser(userId, organizationId);
        MonthlyTimeSummaryService service = CreateService(repository, TimeZoneInfo.Utc, currentUser);

        IReadOnlyList<Mycroft.Server.Application.Contracts.CoreTracking.MonthlyTimeSummaryDto> result =
            await service.GetAsync(monthStart.Year, monthStart.Month);

        result.Should().HaveCount(DateTime.DaysInMonth(monthStart.Year, monthStart.Month));
        result[0].LocalDate.Should().Be(monthStart);
        result[^1].LocalDate.Should().Be(monthEnd);
        result.Should().OnlyContain(day => day.TotalMinutes == 0 && !day.IsJustified);
        repository.Verify(item => item.GetMonthlyReadModelAsync(
            userId,
            organizationId,
            monthStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            monthEnd.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            monthStart,
            monthEnd,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_ShouldSplitAcrossMonthBoundaryAndPreserveInclusiveAbsence()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly monthStart = new(today.Year, today.Month, 1);
        DateOnly previousMonthEnd = monthStart.AddDays(-1);
        DateTime entryStart = previousMonthEnd.ToDateTime(new TimeOnly(23, 30), DateTimeKind.Utc);
        DateTime entryEnd = monthStart.ToDateTime(new TimeOnly(0, 30), DateTimeKind.Utc);
        Mock<ITimeTrackingReadRepository> repository = CreateRepository(new MonthlyTimeTrackingReadModel(
            [new TimeTrackingInterval(entryStart, entryEnd)],
            [new TimeTrackingAbsenceRange(monthStart, monthStart.AddDays(1))]));
        MonthlyTimeSummaryService service = CreateService(repository, TimeZoneInfo.Utc);

        IReadOnlyList<Mycroft.Server.Application.Contracts.CoreTracking.MonthlyTimeSummaryDto> result =
            await service.GetAsync(monthStart.Year, monthStart.Month);

        result[0].TotalMinutes.Should().Be(30);
        result[0].IsJustified.Should().BeTrue();
        result[1].IsJustified.Should().BeTrue();
        result[2].IsJustified.Should().BeFalse();
        result[^1].LocalDate.Should().Be(today);
        repository.Verify(item => item.GetMonthlyReadModelAsync(
            It.IsAny<Guid>(),
            It.IsAny<Guid>(),
            monthStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            It.IsAny<DateTime>(),
            monthStart,
            It.Is<DateOnly>(end => end == today),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_ShouldRoundUpTheAggregatedDailyDurationOnlyOnce()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly monthStart = new(today.Year, today.Month, 1);
        DateTime dayStartUtc = monthStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        MonthlyTimeTrackingReadModel readModel = new(
        [
            new TimeTrackingInterval(dayStartUtc.AddSeconds(5), dayStartUtc.AddSeconds(25)),
            new TimeTrackingInterval(dayStartUtc.AddSeconds(35), dayStartUtc.AddSeconds(55))
        ],
        []);
        MonthlyTimeSummaryService service = CreateService(
            CreateRepository(readModel),
            TimeZoneInfo.Utc);

        IReadOnlyList<Mycroft.Server.Application.Contracts.CoreTracking.MonthlyTimeSummaryDto> result =
            await service.GetAsync(monthStart.Year, monthStart.Month);

        result[0].TotalMinutes.Should().Be(1);
    }

    [Fact]
    public async Task GetAsync_ShouldRejectInvalidAndFutureMonthsBeforeReading()
    {
        Mock<ITimeTrackingReadRepository> repository = CreateRepository();
        MonthlyTimeSummaryService service = CreateService(repository, TimeZoneInfo.Utc);
        DateOnly futureMonth = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(2);

        Func<Task> invalidMonth = () => service.GetAsync(DateTime.UtcNow.Year, 13);
        Func<Task> invalidYear = () => service.GetAsync(10000, 1);
        Func<Task> futureMonthRequest = () => service.GetAsync(futureMonth.Year, futureMonth.Month);

        await invalidMonth.Should().ThrowAsync<ArgumentOutOfRangeException>();
        await invalidYear.Should().ThrowAsync<ArgumentOutOfRangeException>();
        await futureMonthRequest.Should().ThrowAsync<ArgumentOutOfRangeException>();
        repository.Verify(item => item.GetMonthlyReadModelAsync(
            It.IsAny<Guid>(),
            It.IsAny<Guid>(),
            It.IsAny<DateTime>(),
            It.IsAny<DateTime>(),
            It.IsAny<DateOnly>(),
            It.IsAny<DateOnly>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAsync_ShouldUseTwentyThreeHourLocalDayDuringDaylightSavingTransition()
    {
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        DateOnly daylightSavingDate = new(2026, 3, 8);
        (DateTime dayStartUtc, DateTime dayEndUtc) = GetUtcBounds(daylightSavingDate, timeZone);
        Mock<ITimeTrackingReadRepository> repository = CreateRepository(new MonthlyTimeTrackingReadModel(
            [new TimeTrackingInterval(dayStartUtc, dayEndUtc)],
            []));
        MonthlyTimeSummaryService service = CreateService(repository, timeZone);

        IReadOnlyList<Mycroft.Server.Application.Contracts.CoreTracking.MonthlyTimeSummaryDto> result =
            await service.GetAsync(daylightSavingDate.Year, daylightSavingDate.Month);

        result.Single(day => day.LocalDate == daylightSavingDate).TotalMinutes.Should().Be(23 * 60);
    }

    private static Mock<ITimeTrackingReadRepository> CreateRepository(
        MonthlyTimeTrackingReadModel? readModel = null)
    {
        Mock<ITimeTrackingReadRepository> repository = new();
        repository.Setup(item => item.GetMonthlyReadModelAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateOnly>(),
                It.IsAny<DateOnly>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModel ?? new MonthlyTimeTrackingReadModel([], []));
        return repository;
    }

    private static Mock<ICurrentUser> CreateCurrentUser(Guid userId, Guid organizationId)
    {
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.OrganizationId).Returns(organizationId);
        return currentUser;
    }

    private static MonthlyTimeSummaryService CreateService(
        Mock<ITimeTrackingReadRepository> repository,
        TimeZoneInfo timeZone,
        Mock<ICurrentUser>? currentUser = null)
    {
        Mock<ITimeZoneProvider> timeZoneProvider = new();
        timeZoneProvider.SetupGet(provider => provider.TimeZone).Returns(timeZone);
        timeZoneProvider.SetupGet(provider => provider.TimeZoneId).Returns(timeZone.Id);
        return new MonthlyTimeSummaryService(
            repository.Object,
            timeZoneProvider.Object,
            (currentUser ?? CreateCurrentUser(Guid.NewGuid(), Guid.NewGuid())).Object);
    }

    private static (DateTime StartUtc, DateTime EndUtc) GetUtcBounds(DateOnly date, TimeZoneInfo timeZone)
    {
        DateTime start = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        DateTime end = DateTime.SpecifyKind(date.AddDays(1).ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        return (
            TimeZoneInfo.ConvertTimeToUtc(start, timeZone),
            TimeZoneInfo.ConvertTimeToUtc(end, timeZone));
    }
}