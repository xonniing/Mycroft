using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Validators.Tasks;

public sealed class TaskTrashRequestValidator : AbstractValidator<TrashTaskRequest>
{
    public TaskTrashRequestValidator()
    {
        RuleFor(request => request.TaskId)
            .NotEmpty();
    }
}