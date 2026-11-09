using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Ports.Tasks;

public interface ITaskHistoryReadRepository
{
    /// <summary>
    /// Gets the history events for a task in the specified organization.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="organizationId">The authenticated organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task history events.</returns>
    Task<IReadOnlyList<TaskHistoryEventResponse>> GetTaskHistoryAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}