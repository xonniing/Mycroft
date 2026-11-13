using FluentValidation;
using Mycroft.Server.Application.Contracts.Projects;

namespace Mycroft.Server.Application.Validators.Projects;

public sealed class UpdateProjectRequestValidator : AbstractValidator<UpdateProjectRequest>
{
    public UpdateProjectRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(150);
    }
}