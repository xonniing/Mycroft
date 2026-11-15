using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Persistence.Entities.Workspace;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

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

    /// <inheritdoc />
    public async Task<TaskUpdateResult> UpdateAsync(
        Guid taskId,
        Guid organizationId,
        string title,
        string? description,
        int estimatedHours,
        Guid projectId,
        WorkspaceTaskStatus status,
        string? blockedReason,
        DateTime? expectedUpdatedAt,
        Guid actorId,
        CancellationToken cancellationToken = default,
        DateTime? dueDate = null)
    {
        WorkspaceTask? task = await dbContext.Tasks.SingleOrDefaultAsync(
            candidate => candidate.Id == taskId
                && candidate.OrganizationId == organizationId
                && !candidate.IsDeleted,
            cancellationToken);

        if (task is null)
        {
            return TaskUpdateResult.NotAvailable();
        }

        List<Project> projects = await dbContext.Projects
            .AsNoTracking()
            .Where(project => project.OrganizationId == organizationId
                && !project.IsDeleted
                && (project.Id == task.ProjectId || project.Id == projectId))
            .ToListAsync(cancellationToken);

        Project? currentProject = projects.SingleOrDefault(project => project.Id == task.ProjectId);
        Project? targetProject = projects.SingleOrDefault(project => project.Id == projectId);

        if (currentProject is null || targetProject is null)
        {
            return TaskUpdateResult.NotAvailable();
        }

        if (currentProject.IsArchived || targetProject.IsArchived)
        {
            return TaskUpdateResult.ProjectArchived();
        }

        if (task.UpdatedAt != expectedUpdatedAt)
        {
            return TaskUpdateResult.Conflict();
        }

        string actorNameSnapshot = await dbContext.Users
            .AsNoTracking()
            .Where(user => user.Id == actorId
                && user.OrganizationId == organizationId
                && !user.IsDeleted)
            .Select(user => user.FullName)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("The task actor is unavailable in this organization.");

        if (string.IsNullOrWhiteSpace(actorNameSnapshot))
        {
            throw new InvalidOperationException("The task actor is unavailable in this organization.");
        }

        WorkspaceTaskStatus previousStatus = task.Status;
        IReadOnlyList<TaskFieldChange> changes = task.UpdateEditableFields(
            title,
            description,
            estimatedHours,
            projectId,
            status,
            blockedReason,
            dueDate);

        if (changes.Count == 0)
        {
            return TaskUpdateResult.NoOp();
        }

        DateTime updatedAt = DateTime.UtcNow;
        if (task.UpdatedAt is DateTime previousUpdatedAt && updatedAt <= previousUpdatedAt)
        {
            updatedAt = DateTime.SpecifyKind(previousUpdatedAt.AddTicks(1), DateTimeKind.Utc);
        }

        task.UpdatedAt = updatedAt;
        bool statusChanged = previousStatus != task.Status;
        TaskStatusTransition? transition = null;

        if (statusChanged)
        {
            transition = TaskStatusTransition.Create(
                Guid.NewGuid(),
                task.Id,
                organizationId,
                previousStatus,
                task.Status,
                updatedAt,
                actorId,
                actorNameSnapshot,
                task.Title,
                task.Status == WorkspaceTaskStatus.Blocked ? task.BlockedReason : null,
                changes);
            dbContext.TaskStatusTransitions.Add(transition);
        }

        ActivityFeedEvent activityFeedEvent = ActivityFeedEvent.Create(
            Guid.NewGuid(),
            actorId,
            actorNameSnapshot,
            statusChanged ? ActivityFeedAction.TaskStatusChanged : ActivityFeedAction.TaskUpdated,
            task.Id,
            task.Title,
            organizationId,
            updatedAt,
            statusChanged ? previousStatus : null,
            statusChanged ? task.Status : null,
            changes: changes);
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

            if (transition is not null)
            {
                dbContext.Entry(transition).State = EntityState.Detached;
            }

            return TaskUpdateResult.Conflict();
        }

        return TaskUpdateResult.Updated(changes);
    }

    /// <inheritdoc />
    public async Task<TaskUpdateResult> RescheduleDueDateAsync(
        Guid taskId,
        Guid organizationId,
        DateTime dueDate,
        DateTime? expectedUpdatedAt,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        WorkspaceTask? task = await dbContext.Tasks.SingleOrDefaultAsync(
            candidate => candidate.Id == taskId
                && candidate.OrganizationId == organizationId
                && !candidate.IsDeleted,
            cancellationToken);

        if (task?.DueDate is null)
        {
            return TaskUpdateResult.NotAvailable();
        }

        Project? project = await dbContext.Projects
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.Id == task.ProjectId
                && candidate.OrganizationId == organizationId
                && !candidate.IsDeleted,
                cancellationToken);

        if (project is null)
        {
            return TaskUpdateResult.NotAvailable();
        }

        if (project.IsArchived)
        {
            return TaskUpdateResult.ProjectArchived();
        }

        if (task.UpdatedAt != expectedUpdatedAt)
        {
            return TaskUpdateResult.Conflict();
        }

        string actorNameSnapshot = await dbContext.Users
            .AsNoTracking()
            .Where(user => user.Id == actorId
                && user.OrganizationId == organizationId
                && !user.IsDeleted)
            .Select(user => user.FullName)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("The task actor is unavailable in this organization.");

        if (string.IsNullOrWhiteSpace(actorNameSnapshot))
        {
            throw new InvalidOperationException("The task actor is unavailable in this organization.");
        }

        IReadOnlyList<TaskFieldChange> changes = task.RescheduleDueDate(dueDate);
        if (changes.Count == 0)
        {
            return TaskUpdateResult.NoOp();
        }

        DateTime updatedAt = DateTime.UtcNow;
        if (task.UpdatedAt is DateTime previousUpdatedAt && updatedAt <= previousUpdatedAt)
        {
            updatedAt = DateTime.SpecifyKind(previousUpdatedAt.AddTicks(1), DateTimeKind.Utc);
        }

        task.UpdatedAt = updatedAt;
        ActivityFeedEvent activityFeedEvent = ActivityFeedEvent.Create(
            Guid.NewGuid(),
            actorId,
            actorNameSnapshot,
            ActivityFeedAction.TaskUpdated,
            task.Id,
            task.Title,
            organizationId,
            updatedAt,
            changes: changes);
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
            return TaskUpdateResult.Conflict();
        }

        return TaskUpdateResult.Updated(changes);
    }
}