namespace Mycroft.Server.Domain.Repositories;

public interface IOwnProfileRepository
{
    /// <summary>
    /// Updates the full name of an active user within the specified organization.
    /// </summary>
    /// <param name="userId">The authenticated user's identifier.</param>
    /// <param name="organizationId">The authenticated user's organization identifier.</param>
    /// <param name="fullName">The replacement full name.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>True when the user was found and updated; otherwise, false.</returns>
    Task<bool> UpdateFullNameAsync(
        Guid userId,
        Guid organizationId,
        string fullName,
        CancellationToken cancellationToken = default);
}