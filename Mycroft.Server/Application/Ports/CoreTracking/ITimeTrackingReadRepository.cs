using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Ports.CoreTracking;

public interface ITimeTrackingReadRepository
{
    /// <summary>
    /// Reads the user's entries intersecting a UTC interval in the specified organization.
    /// </summary>
    Task<IReadOnlyList<DailyTimeEntryDto>> GetEntriesIntersectingAsync(
        Guid userId,
        Guid organizationId,
        DateTime dayStartUtc,
        DateTime dayEndUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the user's absence covering a local calendar date in the specified organization.
    /// </summary>
    Task<UserAbsenceDto?> GetAbsenceForDateAsync(
        Guid userId,
        Guid organizationId,
        DateOnly localDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the time intervals and absence date ranges intersecting a local calendar period.
    /// </summary>
    Task<MonthlyTimeTrackingReadModel> GetMonthlyReadModelAsync(
        Guid userId,
        Guid organizationId,
        DateTime periodStartUtc,
        DateTime periodEndUtc,
        DateOnly periodStartLocal,
        DateOnly periodEndLocal,
        CancellationToken cancellationToken = default);
}