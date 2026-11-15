using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Ports.Tasks;

public interface ITaskReadRepository
{
    /// <summary>
    /// Gets a tenant-scoped, filtered and paginated task list.
    /// </summary>
    /// <param name="request">The validated list filters and page settings.</param>
    /// <param name="organizationId">The authenticated organization identifier.</param>
    /// <param name="defaultAssigneeId">The authenticated user for the default view.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The requested task page and total count.</returns>
    Task<TaskListResponse> GetTasksAsync(
        TaskFilterRequest request,
        Guid organizationId,
        Guid defaultAssigneeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the tenant-scoped task details required to edit a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="organizationId">The authenticated organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task details when the task is available; otherwise, null.</returns>
    Task<TaskForEditResponse?> GetTaskForEditAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromException<TaskForEditResponse?>(
            new NotSupportedException("Task editing reads are not implemented by this repository yet."));
    }

    /// <summary>
    /// Gets the tenant-scoped fields required to authorize a due-date change.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="organizationId">The authenticated organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The update context when the task is available; otherwise, null.</returns>
    Task<TaskDueDateUpdateContext?> GetTaskDueDateUpdateContextAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}