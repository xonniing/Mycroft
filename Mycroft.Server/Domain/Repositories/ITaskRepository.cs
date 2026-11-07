using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Domain.Repositories;

public interface ITaskRepository
{
    /// <summary>
    /// Adds a task after validating its project belongs to the task organization.
    /// </summary>
    /// <param name="task">The task to persist.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>True when the task was added; otherwise, false when the project is unavailable.</returns>
    Task<bool> AddAsync(WorkspaceTask task, CancellationToken cancellationToken = default);
}