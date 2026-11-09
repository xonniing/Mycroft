using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Domain.Repositories;

public interface ITaskTrashRepository
{
    /// <summary>
    /// Gets a task within its organization for a trash command.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="organizationId">The organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task if it belongs to the organization; otherwise, null.</returns>
    Task<WorkspaceTask?> GetByIdAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists an authorized trash mutation and its actor-dependent records atomically.
    /// </summary>
    /// <param name="task">The task after its domain mutation.</param>
    /// <param name="actorId">The user who performed the mutation.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task UpdateAsync(
        WorkspaceTask task,
        Guid actorId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Purges tasks whose soft-delete period has expired.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task PurgeExpiredTasksAsync(CancellationToken cancellationToken = default);
}