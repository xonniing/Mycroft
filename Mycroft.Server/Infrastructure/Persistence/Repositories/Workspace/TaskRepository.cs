using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.Workspace;

internal sealed class TaskRepository(MycroftDbContext dbContext) : ITaskRepository
{
    /// <inheritdoc />
    public async Task<bool> AddAsync(
        WorkspaceTask task,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);

        bool projectIsAvailable = await dbContext.Projects.AnyAsync(
            project => project.Id == task.ProjectId
                && project.OrganizationId == task.OrganizationId
                && !project.IsDeleted
                && !project.IsArchived,
            cancellationToken);

        if (!projectIsAvailable)
        {
            return false;
        }

        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}