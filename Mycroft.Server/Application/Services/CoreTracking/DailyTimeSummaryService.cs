using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Helpers.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Application.Services.CoreTracking;

public sealed class DailyTimeSummaryService(
    ITimeTrackingReadRepository timeTrackingReadRepository,
    ITimeZoneProvider timeZoneProvider,
    ICurrentUser currentUser) : IDailyTimeSummaryService
{
    /// <inheritdoc />
    public async Task<DailyTimeSummaryDto> GetAsync(
        DateOnly localDate,
        CancellationToken cancellationToken = default)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateOnly serverLocalDate = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(utcNow, timeZoneProvider.TimeZone));

        if (localDate > serverLocalDate)
        {
            throw new ArgumentOutOfRangeException(nameof(localDate), "Future dates cannot be queried.");
        }

        (DateTime dayStartUtc, DateTime dayEndUtc) = DailyTimeSummaryCalculator.GetUtcBounds(
            localDate,
            timeZoneProvider.TimeZone);

        IReadOnlyList<DailyTimeEntryDto> entries = await timeTrackingReadRepository.GetEntriesIntersectingAsync(
            currentUser.UserId,
            currentUser.OrganizationId,
            dayStartUtc,
            dayEndUtc,
            cancellationToken);

        UserAbsenceDto? absence = await timeTrackingReadRepository.GetAbsenceForDateAsync(
            currentUser.UserId,
            currentUser.OrganizationId,
            localDate,
            cancellationToken);

        int totalMinutes = DailyTimeSummaryCalculator.CalculateTotalMinutes(
            entries.Select(entry => new TimeTrackingInterval(entry.StartTime, entry.EndTime)),
            dayStartUtc,
            dayEndUtc);
        IReadOnlyList<DailyTimeEntryDto> dailyEntries = entries
            .Select(entry =>
            {
                TimeTrackingInterval interval = DailyTimeSummaryCalculator.ClipToDay(
                    new TimeTrackingInterval(entry.StartTime, entry.EndTime),
                    dayStartUtc,
                    dayEndUtc);
                return entry with { StartTime = interval.StartTime, EndTime = interval.EndTime };
            })
            .ToList();

        return new DailyTimeSummaryDto(
            localDate,
            totalMinutes,
            absence is not null,
            absence,
            dailyEntries);
    }

}