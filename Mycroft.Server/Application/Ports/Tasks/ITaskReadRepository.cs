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
}