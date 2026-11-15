using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Persistence.Entities.Workspace;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using TaskStatusChangeOutcome = Mycroft.Server.Domain.Entities.Workspace.TaskStatusChangeOutcome;
using TaskStatusChangeResult = Mycroft.Server.Domain.Entities.Workspace.TaskStatusChangeResult;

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
        TaskStatusChangeResult result = await ChangeStatusWithResultAsync(
            taskId,
            organizationId,
            newStatus,
            comment,
            actorId,
            cancellationToken);

        return result.Outcome == TaskStatusChangeOutcome.Changed;
    }

    /// <inheritdoc />
    public async Task<TaskStatusChangeResult> ChangeStatusWithResultAsync(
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
            return TaskStatusChangeResult.NotAvailable();
        }

        bool? projectIsArchived = await dbContext.Projects
            .AsNoTracking()
            .Where(project => project.Id == task.ProjectId
                && project.OrganizationId == organizationId)
            .Select(project => (bool?)project.IsArchived)
            .SingleOrDefaultAsync(cancellationToken);

        if (projectIsArchived is null)
        {
            return TaskStatusChangeResult.NotAvailable();
        }

        if (projectIsArchived.Value)
        {
            return TaskStatusChangeResult.ProjectArchived();
        }

        if (task.Status == newStatus)
        {
            return TaskStatusChangeResult.NoOp();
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
        if (task.UpdatedAt is DateTime previousUpdatedAt && createdAt <= previousUpdatedAt)
        {
            createdAt = DateTime.SpecifyKind(previousUpdatedAt.AddTicks(1), DateTimeKind.Utc);
        }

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
        task.UpdatedAt = createdAt;
        dbContext.TaskStatusTransitions.Add(transition);
        activityFeedRepository.Append(activityFeedEvent);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            dbContext.Entry(task).CurrentValues.SetValues(dbContext.Entry(task).OriginalValues);
            dbContext.Entry(task).State = EntityState.Unchanged;
            dbContext.Entry(activityFeedEvent).State = EntityState.Detached;
            dbContext.Entry(transition).State = EntityState.Detached;

            return TaskStatusChangeResult.Conflict();
        }

        return TaskStatusChangeResult.Changed();
    }
}