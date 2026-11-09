using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskTrashService(
    ITaskTrashRepository taskTrashRepository,
    ITaskTrashReadRepository taskTrashReadRepository,
    ICurrentUser currentUser,
    IValidator<TrashTaskRequest> requestValidator) : ITaskTrashService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<TrashTaskResponse>> GetRestorableTasksAsync(
        CancellationToken cancellationToken = default)
    {
        return taskTrashReadRepository.GetRestorableTasksAsync(
            currentUser.OrganizationId,
            DateTime.UtcNow,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(
        TrashTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        WorkspaceTask task = await GetTaskAsync(request.TaskId, cancellationToken);
        bool isCreator = task.CreatedById == currentUser.UserId;
        bool isManagerOrAdmin = currentUser.Role is UserRole.Manager or UserRole.Admin;
        if (!isCreator && !isManagerOrAdmin)
        {
            throw new UnauthorizedAccessException("The current user cannot delete this task.");
        }

        if (task.IsDeleted)
        {
            return;
        }

        task.MarkAsDeleted();
        await taskTrashRepository.UpdateAsync(task, currentUser.UserId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task RestoreAsync(
        TrashTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        WorkspaceTask task = await GetTaskAsync(request.TaskId, cancellationToken);
        if (task.CreatedById != currentUser.UserId)
        {
            throw new UnauthorizedAccessException("The current user cannot restore this task.");
        }

        try
        {
            task.Restore(currentUser.UserId, DateTime.UtcNow);
        }
        catch (DomainRuleException exception)
        {
            throw new TaskRestorationConflictException(exception.Message);
        }

        await taskTrashRepository.UpdateAsync(task, currentUser.UserId, cancellationToken);
    }

    private async Task<WorkspaceTask> GetTaskAsync(Guid taskId, CancellationToken cancellationToken)
    {
        return await taskTrashRepository.GetByIdAsync(
                taskId,
                currentUser.OrganizationId,
                cancellationToken)
            ?? throw new KeyNotFoundException("The task does not exist in this organization.");
    }
}