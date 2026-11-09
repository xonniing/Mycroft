using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Repositories;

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
            bool changed = await taskStatusRepository.ChangeStatusAsync(
                taskId,
                currentUser.OrganizationId,
                request.NewStatus,
                request.Comment,
                currentUser.UserId,
                cancellationToken);

            if (!changed)
            {
                throw new KeyNotFoundException("The task does not exist in this organization.");
            }
        }
        catch (DomainRuleException)
        {
            throw new TaskStatusConflictException();
        }
    }
}