using Mycroft.Server.Domain.Entities.Workspace;
using Task = System.Threading.Tasks.Task;

namespace Mycroft.Server.Domain.Repositories;

public interface IProjectRepository
{
    /// <summary>
    /// Adds a project to its organization.
    /// </summary>
    /// <param name="project">The project to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task AddAsync(Project project, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a project's name when it belongs to the specified organization.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <param name="organizationId">The owning organization identifier.</param>
    /// <param name="name">The new project name.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>True when the project was updated; otherwise, false.</returns>
    Task<bool> UpdateNameAsync(
        Guid projectId,
        Guid organizationId,
        string name,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks a project's deletion when it belongs to the specified organization.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <param name="organizationId">The owning organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>True when the project was marked deleted; otherwise, false.</returns>
    Task<bool> SoftDeleteAsync(
        Guid projectId,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}