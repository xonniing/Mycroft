using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Ports.Tasks;

public interface ITaskTrashReadRepository
{
    /// <summary>
    /// Gets tasks that can still be restored in the authenticated organization.
    /// </summary>
    /// <param name="organizationId">The authenticated organization identifier.</param>
    /// <param name="currentUtcTime">The current UTC time used for the recovery window.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>Restorable task identifiers, titles, and deletion timestamps.</returns>
    Task<IReadOnlyList<TrashTaskResponse>> GetRestorableTasksAsync(
        Guid organizationId,
        DateTime currentUtcTime,
        CancellationToken cancellationToken = default);
}