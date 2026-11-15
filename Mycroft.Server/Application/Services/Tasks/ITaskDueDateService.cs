using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Services.Tasks;

public interface ITaskDueDateService
{
    /// <summary>
    /// Reschedules an existing due date for the authenticated task assignee or a manager.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="request">The destination day and expected concurrency timestamp.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes when the due date is saved.</returns>
    Task RescheduleAsync(
        Guid taskId,
        RescheduleTaskDueDateRequest request,
        CancellationToken cancellationToken = default);
}