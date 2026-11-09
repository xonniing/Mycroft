using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Validators.Tasks;

public sealed class ChangeTaskStatusRequestValidator : AbstractValidator<ChangeTaskStatusRequest>
{
    private const int MAX_COMMENT_LENGTH = 255;

    public ChangeTaskStatusRequestValidator()
    {
        RuleFor(request => request.NewStatus)
            .IsInEnum();

        RuleFor(request => request.Comment)
            .MaximumLength(MAX_COMMENT_LENGTH)
            .When(request => request.NewStatus == WorkspaceTaskStatus.Blocked);

        RuleFor(request => request.Comment)
            .Must(comment => !string.IsNullOrWhiteSpace(comment))
            .When(request => request.NewStatus == WorkspaceTaskStatus.Blocked)
            .WithMessage("A comment is required when transitioning to Blocked.");
    }
}