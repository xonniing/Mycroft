using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.CoreTracking;

internal sealed class TimeTrackingReadRepository(IDbConnectionFactory connectionFactory)
    : ITimeTrackingReadRepository
{
    private const string GET_ENTRIES_INTERSECTING_SQL = """
        SELECT
            entry.Id,
            entry.TaskId,
            task.Title AS TaskTitle,
            entry.StartTime,
            entry.EndTime
        FROM TimeEntries AS entry
        INNER JOIN Tasks AS task
            ON task.Id = entry.TaskId
            AND task.OrganizationId = entry.OrganizationId
        WHERE entry.UserId = @UserId
            AND entry.OrganizationId = @OrganizationId
            AND entry.StartTime < @DayEndUtc
            AND entry.EndTime > @DayStartUtc
        ORDER BY entry.StartTime ASC, entry.Id ASC;
        """;
    private const string GET_ABSENCE_FOR_DATE_SQL = """
        SELECT
            absence.Id,
            absence.StartDate,
            absence.EndDate,
            absence.AbsenceType,
            absence.CreatedAt
        FROM UserAbsence AS absence
        WHERE absence.UserId = @UserId
            AND absence.OrganizationId = @OrganizationId
            AND absence.StartDate <= @LocalDate
            AND absence.EndDate >= @LocalDate;
        """;
    private const string GET_MONTHLY_READ_MODEL_SQL = """
        SELECT entry.StartTime, entry.EndTime
        FROM TimeEntries AS entry
        WHERE entry.UserId = @UserId
            AND entry.OrganizationId = @OrganizationId
            AND entry.StartTime < @PeriodEndUtc
            AND entry.EndTime > @PeriodStartUtc
        ORDER BY entry.StartTime ASC, entry.Id ASC;

        SELECT absence.StartDate, absence.EndDate
        FROM UserAbsence AS absence
        WHERE absence.UserId = @UserId
            AND absence.OrganizationId = @OrganizationId
            AND absence.StartDate <= @PeriodEndLocal
            AND absence.EndDate >= @PeriodStartLocal;
        """;

    /// <inheritdoc />
    public async Task<IReadOnlyList<DailyTimeEntryDto>> GetEntriesIntersectingAsync(
        Guid userId,
        Guid organizationId,
        DateTime dayStartUtc,
        DateTime dayEndUtc,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<TimeTrackingReadRow> rows = await connection.QueryAsync<TimeTrackingReadRow>(
            new CommandDefinition(
                GET_ENTRIES_INTERSECTING_SQL,
                new
                {
                    UserId = userId,
                    OrganizationId = organizationId,
                    DayStartUtc = dayStartUtc,
                    DayEndUtc = dayEndUtc
                },
                cancellationToken: cancellationToken));

        return rows.Select(row => new DailyTimeEntryDto(
            row.Id,
            row.TaskId,
            row.TaskTitle,
            DateTime.SpecifyKind(row.StartTime, DateTimeKind.Utc),
            DateTime.SpecifyKind(row.EndTime, DateTimeKind.Utc))).AsList();
    }

    /// <inheritdoc />
    public async Task<UserAbsenceDto?> GetAbsenceForDateAsync(
        Guid userId,
        Guid organizationId,
        DateOnly localDate,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        UserAbsenceReadRow? row = await connection.QuerySingleOrDefaultAsync<UserAbsenceReadRow>(
            new CommandDefinition(
                GET_ABSENCE_FOR_DATE_SQL,
                new { UserId = userId, OrganizationId = organizationId, LocalDate = localDate },
                cancellationToken: cancellationToken));

        return row is null
            ? null
            : new UserAbsenceDto(
                row.Id,
                DateOnly.FromDateTime(row.StartDate),
                DateOnly.FromDateTime(row.EndDate),
                (AbsenceType)row.AbsenceType,
                DateTime.SpecifyKind(row.CreatedAt, DateTimeKind.Utc));
    }

    /// <inheritdoc />
    public async Task<MonthlyTimeTrackingReadModel> GetMonthlyReadModelAsync(
        Guid userId,
        Guid organizationId,
        DateTime periodStartUtc,
        DateTime periodEndUtc,
        DateOnly periodStartLocal,
        DateOnly periodEndLocal,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        using SqlMapper.GridReader results = await connection.QueryMultipleAsync(
            new CommandDefinition(
                GET_MONTHLY_READ_MODEL_SQL,
                new
                {
                    UserId = userId,
                    OrganizationId = organizationId,
                    PeriodStartUtc = periodStartUtc,
                    PeriodEndUtc = periodEndUtc,
                    PeriodStartLocal = periodStartLocal,
                    PeriodEndLocal = periodEndLocal
                },
                cancellationToken: cancellationToken));

        IEnumerable<MonthlyTimeTrackingIntervalReadRow> intervalRows = await results
            .ReadAsync<MonthlyTimeTrackingIntervalReadRow>();
        IEnumerable<MonthlyTimeTrackingAbsenceReadRow> absenceRows = await results
            .ReadAsync<MonthlyTimeTrackingAbsenceReadRow>();

        return new MonthlyTimeTrackingReadModel(
            intervalRows.Select(row => new TimeTrackingInterval(
                DateTime.SpecifyKind(row.StartTime, DateTimeKind.Utc),
                DateTime.SpecifyKind(row.EndTime, DateTimeKind.Utc))).AsList(),
            absenceRows.Select(row => new TimeTrackingAbsenceRange(
                DateOnly.FromDateTime(row.StartDate),
                DateOnly.FromDateTime(row.EndDate))).AsList());
    }
}