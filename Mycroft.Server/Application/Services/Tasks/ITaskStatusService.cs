using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Services.Tasks;

public interface ITaskStatusService
{
    /// <summary>
    /// Changes a task's status in the authenticated organization.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="request">The requested status and optional comment.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task ChangeStatusAsync(
        Guid taskId,
        ChangeTaskStatusRequest request,
        CancellationToken cancellationToken = default);
}