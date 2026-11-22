using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Application.Services.CoreTracking;

public sealed class DailyTimeSummaryService(
    ITimeTrackingReadRepository timeTrackingReadRepository,
    ITimeZoneProvider timeZoneProvider,
    ICurrentUser currentUser) : IDailyTimeSummaryService
{
    private const long TICKS_PER_MINUTE = TimeSpan.TicksPerMinute;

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

        DateTime localDayStart = DateTime.SpecifyKind(
            localDate.ToDateTime(TimeOnly.MinValue),
            DateTimeKind.Unspecified);
        DateTime localDayEnd = DateTime.SpecifyKind(
            localDate.AddDays(1).ToDateTime(TimeOnly.MinValue),
            DateTimeKind.Unspecified);
        DateTime dayStartUtc = ConvertLocalBoundaryToUtc(localDayStart, timeZoneProvider.TimeZone);
        DateTime dayEndUtc = ConvertLocalBoundaryToUtc(localDayEnd, timeZoneProvider.TimeZone);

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

        long totalTicks = entries.Sum(entry => GetIntersectionTicks(entry, dayStartUtc, dayEndUtc));
        int totalMinutes = checked((int)((totalTicks + TICKS_PER_MINUTE - 1) / TICKS_PER_MINUTE));
        IReadOnlyList<DailyTimeEntryDto> dailyEntries = entries
            .Select(entry => ClipEntryToDay(entry, dayStartUtc, dayEndUtc))
            .ToList();

        return new DailyTimeSummaryDto(
            localDate,
            totalMinutes,
            absence is not null,
            absence,
            dailyEntries);
    }

    private static long GetIntersectionTicks(
        DailyTimeEntryDto entry,
        DateTime dayStartUtc,
        DateTime dayEndUtc)
    {
        DateTime intersectionStart = entry.StartTime > dayStartUtc ? entry.StartTime : dayStartUtc;
        DateTime intersectionEnd = entry.EndTime < dayEndUtc ? entry.EndTime : dayEndUtc;

        return Math.Max(0, (intersectionEnd - intersectionStart).Ticks);
    }

    private static DailyTimeEntryDto ClipEntryToDay(
        DailyTimeEntryDto entry,
        DateTime dayStartUtc,
        DateTime dayEndUtc)
    {
        DateTime intersectionStart = entry.StartTime > dayStartUtc ? entry.StartTime : dayStartUtc;
        DateTime intersectionEnd = entry.EndTime < dayEndUtc ? entry.EndTime : dayEndUtc;

        return entry with { StartTime = intersectionStart, EndTime = intersectionEnd };
    }

    private static DateTime ConvertLocalBoundaryToUtc(DateTime localBoundary, TimeZoneInfo timeZone)
    {
        if (timeZone.IsInvalidTime(localBoundary))
        {
            DateTime upperBound = localBoundary;
            do
            {
                upperBound = upperBound.AddMinutes(1);
            }
            while (timeZone.IsInvalidTime(upperBound));

            DateTime lowerBound = upperBound.AddMinutes(-1);
            while (upperBound.Ticks - lowerBound.Ticks > 1)
            {
                long middleTicks = lowerBound.Ticks + ((upperBound.Ticks - lowerBound.Ticks) / 2);
                DateTime middle = new(middleTicks, DateTimeKind.Unspecified);
                if (timeZone.IsInvalidTime(middle))
                {
                    lowerBound = middle;
                }
                else
                {
                    upperBound = middle;
                }
            }

            localBoundary = upperBound;
        }

        if (timeZone.IsAmbiguousTime(localBoundary))
        {
            TimeSpan earliestOccurrenceOffset = timeZone.GetAmbiguousTimeOffsets(localBoundary).Max();
            return new DateTimeOffset(localBoundary, earliestOccurrenceOffset).UtcDateTime;
        }

        return TimeZoneInfo.ConvertTimeToUtc(localBoundary, timeZone);
    }
}