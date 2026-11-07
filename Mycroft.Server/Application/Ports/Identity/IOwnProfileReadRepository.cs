using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Ports.Identity;

public interface IOwnProfileReadRepository
{
    /// <summary>
    /// Reads an active user's profile within the specified organization.
    /// </summary>
    /// <param name="userId">The authenticated user's identifier.</param>
    /// <param name="organizationId">The authenticated user's organization identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The profile if found; otherwise, null.</returns>
    Task<OwnProfileResponse?> GetByIdAsync(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}