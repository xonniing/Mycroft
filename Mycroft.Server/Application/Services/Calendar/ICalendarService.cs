using Mycroft.Server.Application.Contracts.Calendar;

namespace Mycroft.Server.Application.Services.Calendar;

public interface ICalendarService
{
    /// <summary>
    /// Gets calendar tasks for the authenticated organization and user.
    /// </summary>
    /// <param name="request">The visible interval and optional task filters.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The calendar tasks matching the request.</returns>
    Task<IReadOnlyList<CalendarTaskResponse>> GetTasksAsync(
        CalendarTasksRequest request,
        CancellationToken cancellationToken = default);
}