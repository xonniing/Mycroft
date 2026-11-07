using Mycroft.Server.Application.Contracts.Dashboard;

namespace Mycroft.Server.Application.Ports.Dashboard;

public interface IDashboardReadRepository
{
    /// <summary>
    /// Gets pending and blocked task counts for one user and organization.
    /// </summary>
    Task<DashboardSummaryResponse> GetSummaryAsync(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}