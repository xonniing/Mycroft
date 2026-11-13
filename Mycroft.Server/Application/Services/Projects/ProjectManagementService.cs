using FluentValidation;
using Mycroft.Server.Application.Contracts.Projects;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Task = System.Threading.Tasks.Task;

namespace Mycroft.Server.Application.Services.Projects;

public sealed class ProjectManagementService(
    IProjectRepository projectRepository,
    IProjectReadRepository projectReadRepository,
    ICurrentUser currentUser,
    IValidator<CreateProjectRequest> createProjectValidator,
    IValidator<UpdateProjectRequest> updateProjectValidator) : IProjectManagementService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        return projectReadRepository.GetProjectsAsync(currentUser.OrganizationId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Guid> CreateAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        await createProjectValidator.ValidateAndThrowAsync(request, cancellationToken);

        Project project = new()
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            OrganizationId = currentUser.OrganizationId
        };

        await projectRepository.AddAsync(project, cancellationToken);
        return project.Id;
    }

    /// <inheritdoc />
    public async Task UpdateNameAsync(
        Guid projectId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        await updateProjectValidator.ValidateAndThrowAsync(request, cancellationToken);

        bool updated = await projectRepository.UpdateNameAsync(
            projectId,
            currentUser.OrganizationId,
            request.Name.Trim(),
            cancellationToken);
        if (!updated)
        {
            throw new KeyNotFoundException("The project does not exist in this organization.");
        }
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        bool deleted = await projectRepository.SoftDeleteAsync(
            projectId,
            currentUser.OrganizationId,
            cancellationToken);
        if (!deleted)
        {
            throw new KeyNotFoundException("The project does not exist in this organization.");
        }
    }
}