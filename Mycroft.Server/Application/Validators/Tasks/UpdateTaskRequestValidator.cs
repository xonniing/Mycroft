using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Validators.Tasks;

public sealed class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(request => request.Description)
            .NotEmpty();

        RuleFor(request => request.EstimatedHours)
            .GreaterThan(0);

        RuleFor(request => request.ProjectId)
            .NotEmpty();

        RuleFor(request => request.Status)
            .NotNull()
            .Must(status => status.HasValue && Enum.IsDefined(status.Value))
            .WithMessage("A valid task status is required.");

        When(request => request.Status == WorkspaceTaskStatus.Blocked, () =>
        {
            RuleFor(request => request.Reason)
                .Must(reason => !string.IsNullOrWhiteSpace(reason))
                .WithMessage("A reason is required when the task is blocked.")
                .MaximumLength(255);
        });
    }
}