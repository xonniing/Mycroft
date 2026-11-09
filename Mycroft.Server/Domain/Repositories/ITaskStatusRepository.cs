using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Domain.Repositories;

public interface ITaskStatusRepository
{
    /// <summary>
    /// Changes a task's status after verifying the task and its project belong to the organization.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="organizationId">The authenticated organization's identifier.</param>
    /// <param name="newStatus">The status to transition to.</param>
    /// <param name="comment">The reason for transitioning to Blocked, when applicable.</param>
    /// <param name="actorId">The identifier of the user performing the transition.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>True when the task was changed; otherwise, false when it is unavailable in the organization.</returns>
    Task<bool> ChangeStatusAsync(
        Guid taskId,
        Guid organizationId,
        WorkspaceTaskStatus newStatus,
        string? comment,
        Guid actorId,
        CancellationToken cancellationToken = default);
}