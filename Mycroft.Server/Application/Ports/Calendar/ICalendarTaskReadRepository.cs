using Mycroft.Server.Application.Contracts.Calendar;

namespace Mycroft.Server.Application.Ports.Calendar;

public interface ICalendarTaskReadRepository
{
    /// <summary>
    /// Gets tasks with a due date in the requested interval for one organization.
    /// </summary>
    /// <param name="request">The visible interval and optional task filters.</param>
    /// <param name="organizationId">The authenticated organization identifier.</param>
    /// <param name="defaultAssigneeId">The authenticated user's default assignment filter.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The calendar tasks matching the request.</returns>
    Task<IReadOnlyList<CalendarTaskResponse>> GetTasksAsync(
        CalendarTasksRequest request,
        Guid organizationId,
        Guid defaultAssigneeId,
        CancellationToken cancellationToken = default);
}