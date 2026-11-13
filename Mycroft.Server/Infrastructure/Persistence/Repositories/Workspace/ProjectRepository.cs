using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Task = System.Threading.Tasks.Task;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.Workspace;

internal sealed class ProjectRepository(MycroftDbContext dbContext) : IProjectRepository
{
    /// <inheritdoc />
    public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);

        await dbContext.Projects.AddAsync(project, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateNameAsync(
        Guid projectId,
        Guid organizationId,
        string name,
        CancellationToken cancellationToken = default)
    {
        Project? project = await dbContext.Projects.FirstOrDefaultAsync(
            candidate => candidate.Id == projectId
                && candidate.OrganizationId == organizationId
                && !candidate.IsDeleted
                && !candidate.IsArchived,
            cancellationToken);
        if (project is null)
        {
            return false;
        }

        project.Name = name;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> SoftDeleteAsync(
        Guid projectId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        Project? project = await dbContext.Projects.FirstOrDefaultAsync(
            candidate => candidate.Id == projectId
                && candidate.OrganizationId == organizationId
                && !candidate.IsDeleted
                && !candidate.IsArchived,
            cancellationToken);
        if (project is null)
        {
            return false;
        }

        project.IsDeleted = true;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}