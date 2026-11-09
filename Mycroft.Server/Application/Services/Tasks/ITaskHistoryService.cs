using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Services.Tasks;

public interface ITaskHistoryService
{
    /// <summary>
    /// Gets history events for a task in the authenticated organization.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task history events.</returns>
    Task<IReadOnlyList<TaskHistoryEventResponse>> GetTaskHistoryAsync(
        Guid taskId,
        CancellationToken cancellationToken = default);
}