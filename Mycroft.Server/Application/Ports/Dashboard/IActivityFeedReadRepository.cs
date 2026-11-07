using Mycroft.Server.Application.Contracts.Dashboard;

namespace Mycroft.Server.Application.Ports.Dashboard;

public interface IActivityFeedReadRepository
{
    /// <summary>
    /// Gets up to five recent feed events for one organization.
    /// </summary>
    Task<IReadOnlyList<ActivityItemResponse>> GetRecentActivityAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);
}