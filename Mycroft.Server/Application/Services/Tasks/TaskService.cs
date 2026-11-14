using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskService(
    ITaskRepository taskRepository,
    ITaskReadRepository taskReadRepository,
    IProjectReadRepository projectReadRepository,
    ICurrentUser currentUser,
    IValidator<CreateTaskRequest> createTaskValidator,
    IValidator<TaskFilterRequest> taskFilterValidator) : ITaskService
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
            StartDate = createdAt
        };
        task.SetEstimatedHours(request.EstimatedHours);
        task.SetInitialStatus(initialStatus);

        string? initialStatusReason = initialStatus == WorkspaceTaskStatus.Blocked ? request.Reason : null;
        bool created = await taskRepository.AddAsync(task, initialStatusReason, cancellationToken);
        if (!created)
        {
            throw new KeyNotFoundException("The project does not exist in this organization.");
        }

        return task.Id;
    }
}