using FluentAssertions;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Application.Services.Identity;
using Moq;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.CoreTracking;

public sealed class DailyTimeSummaryServiceTests
{
    [Fact]
    public async Task GetAsync_ShouldSplitOvernightEntryAcrossLocalDatesWithoutLosingTime()
    {
        TimeZoneInfo timeZone = TimeZoneInfo.CreateCustomTimeZone(
            "TestPlusTwo",
            TimeSpan.FromHours(2),
            "Test plus two",
            "Test plus two");
        DateOnly today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone));
        DateOnly yesterday = today.AddDays(-1);
        DateTime yesterdayStartUtc = ToUtc(yesterday, timeZone);
        DateTime todayStartUtc = ToUtc(today, timeZone);
        DateTime tomorrowStartUtc = ToUtc(today.AddDays(1), timeZone);
        DateTime entryStartUtc = yesterdayStartUtc.AddHours(23).AddMinutes(30);
        DateTime entryEndUtc = todayStartUtc.AddMinutes(30);
        DailyTimeEntryDto overnightEntry = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Overnight task",
            entryStartUtc,
            entryEndUtc);
        Mock<ITimeTrackingReadRepository> repository = new();
        repository.Setup(item => item.GetEntriesIntersectingAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([overnightEntry]);
        repository.Setup(item => item.GetAbsenceForDateAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateOnly>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserAbsenceDto?)null);
        DailyTimeSummaryService service = CreateService(repository, timeZone);

        DailyTimeSummaryDto yesterdaySummary = await service.GetAsync(yesterday);
        DailyTimeSummaryDto todaySummary = await service.GetAsync(today);

        repository.Verify(item => item.GetEntriesIntersectingAsync(
            It.IsAny<Guid>(),
            It.IsAny<Guid>(),
            yesterdayStartUtc,
            todayStartUtc,
            It.IsAny<CancellationToken>()), Times.Once);
        repository.Verify(item => item.GetEntriesIntersectingAsync(
            It.IsAny<Guid>(),
            It.IsAny<Guid>(),
            todayStartUtc,
            tomorrowStartUtc,
            It.IsAny<CancellationToken>()), Times.Once);
        yesterdaySummary.TotalMinutes.Should().Be(30);
        todaySummary.TotalMinutes.Should().Be(30);
        yesterdaySummary.Entries.Should().ContainSingle().Which.EndTime.Should().Be(todayStartUtc);
        todaySummary.Entries.Should().ContainSingle().Which.StartTime.Should().Be(todayStartUtc);
        yesterdaySummary.TotalMinutes.Should().Be(yesterdaySummary.Entries.Sum(entry =>
            (int)(entry.EndTime - entry.StartTime).TotalMinutes));
        todaySummary.TotalMinutes.Should().Be(todaySummary.Entries.Sum(entry =>
            (int)(entry.EndTime - entry.StartTime).TotalMinutes));
    }

    [Fact]
    public async Task GetAsync_ShouldRoundUpTheAggregatedFractionOnceAndPreserveAbsenceJustification()
    {
        DateOnly localDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);
        DateTime dayStartUtc = ToUtc(localDate, TimeZoneInfo.Utc);
        DailyTimeEntryDto[] entries =
        [
            CreateEntry(dayStartUtc.AddMinutes(1), dayStartUtc.AddMinutes(1).AddSeconds(20)),
            CreateEntry(dayStartUtc.AddMinutes(2), dayStartUtc.AddMinutes(2).AddSeconds(20))
        ];
        UserAbsenceDto absence = new(
            Guid.NewGuid(),
            localDate,
            localDate,
            Mycroft.Server.Domain.Entities.CoreTracking.AbsenceType.Vacation,
            DateTime.UtcNow);
        Mock<ITimeTrackingReadRepository> repository = new();
        repository.Setup(item => item.GetEntriesIntersectingAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entries);
        repository.Setup(item => item.GetAbsenceForDateAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                localDate,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(absence);
        DailyTimeSummaryService service = CreateService(repository, TimeZoneInfo.Utc);

        DailyTimeSummaryDto result = await service.GetAsync(localDate);

        result.TotalMinutes.Should().Be(1);
        result.IsJustified.Should().BeTrue();
        result.Absence.Should().BeSameAs(absence);
    }

    private static DailyTimeSummaryService CreateService(
        Mock<ITimeTrackingReadRepository> repository,
        TimeZoneInfo timeZone)
    {
        Mock<ITimeZoneProvider> timeZoneProvider = new();
        timeZoneProvider.SetupGet(provider => provider.TimeZone).Returns(timeZone);
        timeZoneProvider.SetupGet(provider => provider.TimeZoneId).Returns(timeZone.Id);
        Mock<ICurrentUser> currentUser = new();
        currentUser.SetupGet(user => user.UserId).Returns(Guid.NewGuid());
        currentUser.SetupGet(user => user.OrganizationId).Returns(Guid.NewGuid());
        return new DailyTimeSummaryService(repository.Object, timeZoneProvider.Object, currentUser.Object);
    }

    private static DailyTimeEntryDto CreateEntry(DateTime startTime, DateTime endTime)
    {
        return new DailyTimeEntryDto(Guid.NewGuid(), Guid.NewGuid(), "Task", startTime, endTime);
    }

    private static DateTime ToUtc(DateOnly date, TimeZoneInfo timeZone)
    {
        DateTime localDayStart = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(localDayStart, timeZone);
    }
}