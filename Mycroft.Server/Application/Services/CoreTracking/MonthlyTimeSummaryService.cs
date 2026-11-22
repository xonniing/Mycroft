using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Helpers.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Application.Services.CoreTracking;

public sealed class MonthlyTimeSummaryService(
    ITimeTrackingReadRepository timeTrackingReadRepository,
    ITimeZoneProvider timeZoneProvider,
    ICurrentUser currentUser) : IMonthlyTimeSummaryService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<MonthlyTimeSummaryDto>> GetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        if (year is < 1 or > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "The year must be between 1 and 9999.");
        }

        if (month is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), "The month must be between 1 and 12.");
        }

        DateOnly monthStart = new(year, month, 1);
        DateTime utcNow = DateTime.UtcNow;
        DateOnly serverLocalDate = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(utcNow, timeZoneProvider.TimeZone));
        DateOnly currentMonthStart = new(serverLocalDate.Year, serverLocalDate.Month, 1);

        if (monthStart > currentMonthStart)
        {
            throw new ArgumentOutOfRangeException(nameof(month), "Future months cannot be queried.");
        }

        DateOnly monthEnd = monthStart.AddMonths(1).AddDays(-1);
        DateOnly lastQueryableDate = monthStart == currentMonthStart
            ? serverLocalDate
            : monthEnd;
        (DateTime periodStartUtc, _) = DailyTimeSummaryCalculator.GetUtcBounds(
            monthStart,
            timeZoneProvider.TimeZone);
        (_, DateTime periodEndUtc) = DailyTimeSummaryCalculator.GetUtcBounds(
            lastQueryableDate,
            timeZoneProvider.TimeZone);

        MonthlyTimeTrackingReadModel readModel = await timeTrackingReadRepository.GetMonthlyReadModelAsync(
            currentUser.UserId,
            currentUser.OrganizationId,
            periodStartUtc,
            periodEndUtc,
            monthStart,
            lastQueryableDate,
            cancellationToken);

        List<MonthlyTimeSummaryDto> summaries = [];
        for (DateOnly localDate = monthStart; localDate <= lastQueryableDate; localDate = localDate.AddDays(1))
        {
            (DateTime dayStartUtc, DateTime dayEndUtc) = DailyTimeSummaryCalculator.GetUtcBounds(
                localDate,
                timeZoneProvider.TimeZone);
            int totalMinutes = DailyTimeSummaryCalculator.CalculateTotalMinutes(
                readModel.Entries,
                dayStartUtc,
                dayEndUtc);
            bool isJustified = readModel.Absences.Any(absence =>
                absence.StartDate <= localDate && absence.EndDate >= localDate);

            summaries.Add(new MonthlyTimeSummaryDto(localDate, totalMinutes, isJustified));
        }

        return summaries;
    }
}