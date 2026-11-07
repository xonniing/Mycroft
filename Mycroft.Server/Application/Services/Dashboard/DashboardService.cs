using Mycroft.Server.Application.Contracts.Dashboard;
using Mycroft.Server.Application.Ports.Dashboard;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Application.Services.Dashboard;

public sealed class DashboardService(
    IDashboardReadRepository dashboardReadRepository,
    IActivityFeedReadRepository activityFeedReadRepository,
    ICurrentUser currentUser) : IDashboardService
{
    /// <inheritdoc />
    public Task<DashboardSummaryResponse> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        return dashboardReadRepository.GetSummaryAsync(
            currentUser.UserId,
            currentUser.OrganizationId,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<ActivityItemResponse>> GetActivityAsync(
        CancellationToken cancellationToken = default)
    {
        return activityFeedReadRepository.GetRecentActivityAsync(
            currentUser.OrganizationId,
            cancellationToken);
    }
}