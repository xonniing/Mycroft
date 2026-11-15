using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using TaskUpdateResult = Mycroft.Server.Domain.Entities.Workspace.TaskUpdateResult;

namespace Mycroft.Server.Domain.Repositories;

public interface ITaskRepository
{
    /// <summary>
    /// Adds a task after validating its project belongs to the task organization.
    /// </summary>
    /// <param name="task">The task to persist.</param>
    /// <param name="initialStatusReason">The initial blocked-status reason, if applicable.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>True when the task was added; otherwise, false when the project is unavailable.</returns>
    Task<bool> AddAsync(
        WorkspaceTask task,
        string? initialStatusReason,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing task and reports the persistence outcome and effective field changes.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="organizationId">The authenticated organization's identifier.</param>
    /// <param name="title">The requested task title.</param>
    /// <param name="description">The requested task description.</param>
    /// <param name="estimatedHours">The requested estimate in whole hours.</param>
    /// <param name="projectId">The requested project identifier.</param>
    /// <param name="status">The requested task status.</param>
    /// <param name="blockedReason">The requested blocked reason, when applicable.</param>
    /// <param name="expectedUpdatedAt">The task timestamp loaded by the editor.</param>
    /// <param name="actorId">The authenticated user's identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The update, no-op, unavailable, conflict, or archived-project outcome.</returns>
    Task<TaskUpdateResult> UpdateAsync(
        Guid taskId,
        Guid organizationId,
        string title,
        string? description,
        int estimatedHours,
        Guid projectId,
        WorkspaceTaskStatus status,
        string? blockedReason,
        DateTime? expectedUpdatedAt,
        Guid actorId,
        CancellationToken cancellationToken = default,
        DateTime? dueDate = null)
    {
        return Task.FromException<TaskUpdateResult>(
            new NotSupportedException("Task updates are not implemented by this repository yet."));
    }

    /// <summary>
    /// Persists a due-date change when the expected update timestamp still matches.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="organizationId">The authenticated organization's identifier.</param>
    /// <param name="dueDate">The requested destination day.</param>
    /// <param name="expectedUpdatedAt">The timestamp observed by the client.</param>
    /// <param name="actorId">The authenticated user's identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The update, no-op, unavailable, conflict, or archived-project outcome.</returns>
    Task<TaskUpdateResult> RescheduleDueDateAsync(
        Guid taskId,
        Guid organizationId,
        DateTime dueDate,
        DateTime? expectedUpdatedAt,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromException<TaskUpdateResult>(
            new NotSupportedException("Task due-date rescheduling is not implemented by this repository yet."));
    }
}