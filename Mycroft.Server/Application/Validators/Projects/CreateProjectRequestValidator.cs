using FluentValidation;
using Mycroft.Server.Application.Contracts.Projects;

namespace Mycroft.Server.Application.Validators.Projects;

public sealed class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(150);
    }
}