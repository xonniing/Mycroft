using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Services.Tasks;

public interface ITaskService
{
    /// <summary>
    /// Gets the authenticated user's filtered task page.
    /// </summary>
    /// <param name="request">The task filters and page settings.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The requested task page.</returns>
    Task<TaskListResponse> GetTasksAsync(
        TaskFilterRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets projects in the authenticated organization.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The organization's projects.</returns>
    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a task for the authenticated user and organization.
    /// </summary>
    /// <param name="request">The task fields supplied by the client.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The identifier of the created task.</returns>
    Task<Guid> CreateTaskAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the authenticated organization's task details required for editing.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task details available to edit.</returns>
    Task<TaskForEditResponse> GetTaskForEditAsync(
        Guid taskId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a task using the authenticated actor and organization.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="request">The requested task fields and expected update timestamp.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task UpdateTaskAsync(
        Guid taskId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default);
}