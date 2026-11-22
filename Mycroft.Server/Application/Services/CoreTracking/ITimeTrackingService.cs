using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Services.CoreTracking;

public interface ITimeTrackingService
{
    /// <summary>
    /// Creates a time entry using local wall-clock values in the configured server time zone.
    /// </summary>
    Task<TimeEntryDto> CreateAsync(
        CreateTimeEntryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the server time zone and current UTC instant.
    /// </summary>
    TimeContextDto GetTimeContext();

    /// <summary>
    /// Gets eligible tasks for the authenticated user's organization.
    /// </summary>
    Task<IReadOnlyList<TrackingTaskDto>> GetEligibleTasksAsync(
        CancellationToken cancellationToken = default);
}