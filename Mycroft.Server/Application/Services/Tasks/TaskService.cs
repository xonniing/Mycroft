using FluentValidation;
using FluentValidation.Results;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using TaskUpdateOutcome = Mycroft.Server.Domain.Entities.Workspace.TaskUpdateOutcome;
using TaskUpdateResult = Mycroft.Server.Domain.Entities.Workspace.TaskUpdateResult;

namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskService(
    ITaskRepository taskRepository,
    ITaskReadRepository taskReadRepository,
    IProjectReadRepository projectReadRepository,
    ICurrentUser currentUser,
    IValidator<CreateTaskRequest> createTaskValidator,
    IValidator<TaskFilterRequest> taskFilterValidator,
    IValidator<UpdateTaskRequest> updateTaskValidator) : ITaskService
{
    /// <inheritdoc />
    public async Task<TaskListResponse> GetTasksAsync(
        TaskFilterRequest request,
        CancellationToken cancellationToken = default)
    {
        await taskFilterValidator.ValidateAndThrowAsync(request, cancellationToken);

        return await taskReadRepository.GetTasksAsync(
            request,
            currentUser.OrganizationId,
            currentUser.UserId,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        return projectReadRepository.GetProjectsAsync(currentUser.OrganizationId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Guid> CreateTaskAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        await createTaskValidator.ValidateAndThrowAsync(request, cancellationToken);

        WorkspaceTaskStatus initialStatus = request.Status!.Value;
        DateTime createdAt = DateTime.UtcNow;
        WorkspaceTask task = new()
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            ProjectId = request.ProjectId,
            OrganizationId = currentUser.OrganizationId,
            CreatedById = currentUser.UserId,
            AssigneeId = currentUser.UserId,
            CreatedAt = createdAt,
            StartDate = createdAt,
            DueDate = request.DueDate?.Date
        };
        task.SetEstimatedHours(request.EstimatedHours);
        string? initialStatusReason = initialStatus == WorkspaceTaskStatus.Blocked ? request.Reason : null;
        task.SetInitialStatus(initialStatus, initialStatusReason);

        bool created = await taskRepository.AddAsync(task, initialStatusReason, cancellationToken);
        if (!created)
        {
            throw new KeyNotFoundException("The project does not exist in this organization.");
        }

        return task.Id;
    }

    /// <inheritdoc />
    public async Task<TaskForEditResponse> GetTaskForEditAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        TaskForEditResponse task = await taskReadRepository.GetTaskForEditAsync(
                taskId,
                currentUser.OrganizationId,
                cancellationToken)
            ?? throw new KeyNotFoundException("The task does not exist in this organization.");

        return task with
        {
            CanEditDueDate = task.AssigneeId == currentUser.UserId || currentUser.Role == UserRole.Manager
        };
    }

    /// <inheritdoc />
    public async Task UpdateTaskAsync(
        Guid taskId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        await updateTaskValidator.ValidateAndThrowAsync(request, cancellationToken);

        TaskForEditResponse? currentTask = await taskReadRepository.GetTaskForEditAsync(
            taskId,
            currentUser.OrganizationId,
            cancellationToken);

        if (currentTask is null)
        {
            throw new KeyNotFoundException("The task does not exist in this organization.");
        }

        DateTime? dueDate = request.DueDate is DateTime requestedDueDate
            && currentTask.DueDate is DateTime currentDueDate
            && requestedDueDate.Date == currentDueDate.Date
                ? currentDueDate
                : request.DueDate?.Date;
        bool canEditDueDate = currentTask.AssigneeId == currentUser.UserId
            || currentUser.Role == UserRole.Manager;
        if (currentTask.DueDate != dueDate && !canEditDueDate)
        {
            throw new TaskDueDateForbiddenException();
        }

        TaskUpdateResult result;
        try
        {
            result = await taskRepository.UpdateAsync(
                taskId,
                currentUser.OrganizationId,
                request.Title.Trim(),
                request.Description.Trim(),
                request.EstimatedHours,
                request.ProjectId,
                request.Status!.Value,
                request.Status == WorkspaceTaskStatus.Blocked ? request.Reason : null,
                request.ExpectedUpdatedAt,
                currentUser.UserId,
                cancellationToken,
                dueDate);
        }
        catch (DomainRuleException)
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(request.Status), "The requested status transition is not valid.")]);
        }

        switch (result.Outcome)
        {
            case TaskUpdateOutcome.Updated:
            case TaskUpdateOutcome.NoOp:
                return;
            case TaskUpdateOutcome.NotAvailable:
                throw new KeyNotFoundException("The task does not exist in this organization.");
            case TaskUpdateOutcome.Conflict:
                throw new TaskEditConflictException();
            case TaskUpdateOutcome.ProjectArchived:
                throw new TaskProjectArchivedException();
            default:
                throw new InvalidOperationException("The task update returned an unknown outcome.");
        }
    }
}