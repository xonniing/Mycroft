using FluentValidation;
using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Validators.Identity;

public sealed class UpdateOwnProfileRequestValidator : AbstractValidator<UpdateOwnProfileRequest>
{
    private const int MAX_FULL_NAME_LENGTH = 150;

    public UpdateOwnProfileRequestValidator()
    {
        RuleFor(request => request.FullName)
            .Must(fullName => !string.IsNullOrWhiteSpace(fullName))
            .WithMessage("El nombre completo es obligatorio.")
            .MaximumLength(MAX_FULL_NAME_LENGTH)
            .WithMessage("El nombre completo no puede superar 150 caracteres.");
    }
}