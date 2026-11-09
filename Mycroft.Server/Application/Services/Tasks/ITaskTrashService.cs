using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Services.Tasks;

public interface ITaskTrashService
{
    /// <summary>
    /// Gets restorable tasks in the authenticated organization.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tasks currently available for restoration.</returns>
    Task<IReadOnlyList<TrashTaskResponse>> GetRestorableTasksAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deletes a task when requested by its creator or an organization manager/admin.
    /// </summary>
    /// <param name="request">The task identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task DeleteAsync(TrashTaskRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Restores a task when requested by its creator within the recovery window.
    /// </summary>
    /// <param name="request">The task identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task RestoreAsync(TrashTaskRequest request, CancellationToken cancellationToken = default);
}