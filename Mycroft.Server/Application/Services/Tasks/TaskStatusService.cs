using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Repositories;
using TaskStatusChangeOutcome = Mycroft.Server.Domain.Entities.Workspace.TaskStatusChangeOutcome;
using TaskStatusChangeResult = Mycroft.Server.Domain.Entities.Workspace.TaskStatusChangeResult;

namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskStatusService(
    ITaskStatusRepository taskStatusRepository,
    ICurrentUser currentUser,
    IValidator<ChangeTaskStatusRequest> requestValidator) : ITaskStatusService
{
    /// <inheritdoc />
    public async Task ChangeStatusAsync(
        Guid taskId,
        ChangeTaskStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        try
        {
            TaskStatusChangeResult result = await taskStatusRepository.ChangeStatusWithResultAsync(
                taskId,
                currentUser.OrganizationId,
                request.NewStatus,
                request.Comment,
                currentUser.UserId,
                cancellationToken);

            switch (result.Outcome)
            {
                case TaskStatusChangeOutcome.Changed:
                case TaskStatusChangeOutcome.NoOp:
                    return;
                case TaskStatusChangeOutcome.NotAvailable:
                    throw new KeyNotFoundException("The task does not exist in this organization.");
                case TaskStatusChangeOutcome.Conflict:
                    throw new TaskStatusConflictException();
                case TaskStatusChangeOutcome.ProjectArchived:
                    throw new TaskProjectArchivedException();
                default:
                    throw new InvalidOperationException("The task status change returned an unknown outcome.");
            }
        }
        catch (DomainRuleException)
        {
            throw new TaskStatusConflictException();
        }
    }
}