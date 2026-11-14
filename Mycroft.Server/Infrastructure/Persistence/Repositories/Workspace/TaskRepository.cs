using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.Workspace;

internal sealed class TaskRepository(
    MycroftDbContext dbContext,
    IActivityFeedRepository activityFeedRepository) : ITaskRepository
{
    /// <inheritdoc />
    public async Task<bool> AddAsync(
        WorkspaceTask task,
        string? initialStatusReason,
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

        string? actorNameSnapshot = await dbContext.Users
            .AsNoTracking()
            .Where(user => user.Id == task.CreatedById
                && user.OrganizationId == task.OrganizationId
                && !user.IsDeleted)
            .Select(user => user.FullName)
            .SingleOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(actorNameSnapshot))
        {
            throw new InvalidOperationException("The task creator is unavailable in this organization.");
        }

        dbContext.Tasks.Add(task);
        activityFeedRepository.Append(ActivityFeedEvent.Create(
            Guid.NewGuid(),
            task.CreatedById,
            actorNameSnapshot,
            ActivityFeedAction.TaskCreated,
            task.Id,
            task.Title,
            task.OrganizationId,
            DateTime.UtcNow,
            newStatus: task.Status,
            reason: initialStatusReason));

        if (task.AssigneeId.HasValue)
        {
            activityFeedRepository.Append(ActivityFeedEvent.Create(
                Guid.NewGuid(),
                task.CreatedById,
                actorNameSnapshot,
                ActivityFeedAction.TaskAssigned,
                task.Id,
                task.Title,
                task.OrganizationId,
                DateTime.UtcNow));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}