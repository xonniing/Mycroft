using Mycroft.Server.Application.Contracts.Projects;
using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Services.Projects;

public interface IProjectManagementService
{
    /// <summary>
    /// Gets non-deleted projects for the authenticated organization.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The organization's available projects.</returns>
    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a project for the authenticated organization.
    /// </summary>
    /// <param name="request">The project name supplied by the user.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The server-generated project identifier.</returns>
    Task<Guid> CreateAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Renames a project in the authenticated organization.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <param name="request">The new project name supplied by the user.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task UpdateNameAsync(
        Guid projectId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deletes a project in the authenticated organization.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task DeleteAsync(Guid projectId, CancellationToken cancellationToken = default);
}