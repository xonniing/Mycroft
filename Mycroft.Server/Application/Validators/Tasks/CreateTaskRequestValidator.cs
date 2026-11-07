using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Validators.Tasks;

public sealed class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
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
    }
}