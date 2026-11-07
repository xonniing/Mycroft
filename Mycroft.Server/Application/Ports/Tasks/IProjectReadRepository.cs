using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Ports.Tasks;

public interface IProjectReadRepository
{
    /// <summary>
    /// Gets the non-deleted projects for an organization.
    /// </summary>
    /// <param name="organizationId">The authenticated organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The organization's projects, or an empty list.</returns>
    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);
}