using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Persistence.Entities.Workspace;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.Workspace;

internal sealed class TaskStatusRepository(
    MycroftDbContext dbContext,
    IActivityFeedRepository activityFeedRepository) : ITaskStatusRepository
{
    /// <inheritdoc />
    public async Task<bool> ChangeStatusAsync(
        Guid taskId,
        Guid organizationId,
        WorkspaceTaskStatus newStatus,
        string? comment,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        WorkspaceTask? task = await dbContext.Tasks.SingleOrDefaultAsync(
            candidate => candidate.Id == taskId
                && candidate.OrganizationId == organizationId
                && dbContext.Projects.Any(project => project.Id == candidate.ProjectId
                    && project.OrganizationId == organizationId),
            cancellationToken);

        if (task is null)
        {
            return false;
        }

        string actorName = await dbContext.Users
            .AsNoTracking()
            .Where(user => user.Id == actorId
                && user.OrganizationId == organizationId
                && !user.IsDeleted)
            .Select(user => user.FullName)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("The task actor is unavailable in this organization.");

        WorkspaceTaskStatus previousStatus = task.Status;
        DateTime createdAt = DateTime.UtcNow;
        TaskStatusTransition transition = TaskStatusTransition.Create(
            Guid.NewGuid(),
            task.Id,
            organizationId,
            previousStatus,
            newStatus,
            createdAt,
            actorId,
            actorName,
            task.Title,
            comment);
        ActivityFeedEvent activityFeedEvent = ActivityFeedEvent.Create(
            Guid.NewGuid(),
            actorId,
            actorName,
            ActivityFeedAction.TaskStatusChanged,
            task.Id,
            task.Title,
            organizationId,
            createdAt,
            previousStatus,
            newStatus);

        task.TransitionTo(newStatus, comment);
        dbContext.TaskStatusTransitions.Add(transition);
        activityFeedRepository.Append(activityFeedEvent);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}