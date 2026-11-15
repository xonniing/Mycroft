using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using TaskUpdateOutcome = Mycroft.Server.Domain.Entities.Workspace.TaskUpdateOutcome;
using TaskUpdateResult = Mycroft.Server.Domain.Entities.Workspace.TaskUpdateResult;

namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskDueDateService(
    ITaskRepository taskRepository,
    ITaskReadRepository taskReadRepository,
    ICurrentUser currentUser,
    IValidator<RescheduleTaskDueDateRequest> requestValidator) : ITaskDueDateService
{
    /// <inheritdoc />
    public async Task RescheduleAsync(
        Guid taskId,
        RescheduleTaskDueDateRequest request,
        CancellationToken cancellationToken = default)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        TaskDueDateUpdateContext? context = await taskReadRepository.GetTaskDueDateUpdateContextAsync(
            taskId,
            currentUser.OrganizationId,
            cancellationToken);

        if (context?.DueDate is null)
        {
            throw new KeyNotFoundException("The task does not exist in this organization or has no due date.");
        }

        if (context.AssigneeId != currentUser.UserId && currentUser.Role != UserRole.Manager)
        {
            throw new TaskDueDateForbiddenException();
        }

        TaskUpdateResult result = await taskRepository.RescheduleDueDateAsync(
            taskId,
            currentUser.OrganizationId,
            request.DueDate,
            request.ExpectedUpdatedAt,
            currentUser.UserId,
            cancellationToken);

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
                throw new InvalidOperationException("The due-date update returned an unknown outcome.");
        }
    }
}