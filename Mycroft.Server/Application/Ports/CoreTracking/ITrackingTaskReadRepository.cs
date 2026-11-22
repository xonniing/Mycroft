using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Ports.CoreTracking;

public interface ITrackingTaskReadRepository
{
    /// <summary>
    /// Gets an eligible task in the specified organization.
    /// </summary>
    Task<TrackingTaskDto?> GetEligibleTaskAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets eligible tasks in the specified organization.
    /// </summary>
    Task<IReadOnlyList<TrackingTaskDto>> GetEligibleTasksAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);
}