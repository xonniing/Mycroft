using Mycroft.Server.Application.Contracts.Dashboard;

namespace Mycroft.Server.Application.Services.Dashboard;

public interface IDashboardService
{
    /// <summary>
    /// Gets the task summary for the authenticated user's organization.
    /// </summary>
    Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets recent activity for the authenticated user's organization.
    /// </summary>
    Task<IReadOnlyList<ActivityItemResponse>> GetActivityAsync(
        CancellationToken cancellationToken = default);
}