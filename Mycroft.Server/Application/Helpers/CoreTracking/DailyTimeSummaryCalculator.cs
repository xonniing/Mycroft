using Mycroft.Server.Application.Ports.CoreTracking;

namespace Mycroft.Server.Application.Helpers.CoreTracking;

internal static class DailyTimeSummaryCalculator
{
    private const long TICKS_PER_MINUTE = TimeSpan.TicksPerMinute;

    public static (DateTime StartUtc, DateTime EndUtc) GetUtcBounds(
        DateOnly localDate,
        TimeZoneInfo timeZone)
    {
        DateTime localDayStart = DateTime.SpecifyKind(
            localDate.ToDateTime(TimeOnly.MinValue),
            DateTimeKind.Unspecified);
        DateTime localDayEnd = DateTime.SpecifyKind(
            localDate.AddDays(1).ToDateTime(TimeOnly.MinValue),
            DateTimeKind.Unspecified);

        return (
            ConvertLocalBoundaryToUtc(localDayStart, timeZone),
            ConvertLocalBoundaryToUtc(localDayEnd, timeZone));
    }

    public static int CalculateTotalMinutes(
        IEnumerable<TimeTrackingInterval> intervals,
        DateTime dayStartUtc,
        DateTime dayEndUtc)
    {
        long totalTicks = intervals.Sum(interval => GetIntersectionTicks(interval, dayStartUtc, dayEndUtc));
        return checked((int)((totalTicks + TICKS_PER_MINUTE - 1) / TICKS_PER_MINUTE));
    }

    public static TimeTrackingInterval ClipToDay(
        TimeTrackingInterval interval,
        DateTime dayStartUtc,
        DateTime dayEndUtc)
    {
        DateTime intersectionStart = interval.StartTime > dayStartUtc ? interval.StartTime : dayStartUtc;
        DateTime intersectionEnd = interval.EndTime < dayEndUtc ? interval.EndTime : dayEndUtc;
        return new TimeTrackingInterval(intersectionStart, intersectionEnd);
    }

    private static long GetIntersectionTicks(
        TimeTrackingInterval interval,
        DateTime dayStartUtc,
        DateTime dayEndUtc)
    {
        TimeTrackingInterval clippedInterval = ClipToDay(interval, dayStartUtc, dayEndUtc);
        return Math.Max(0, (clippedInterval.EndTime - clippedInterval.StartTime).Ticks);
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