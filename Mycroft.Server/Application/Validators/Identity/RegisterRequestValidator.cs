using FluentValidation;
using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Validators.Identity;

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    private const int MAXIMUM_FULL_NAME_LENGTH = 88;
    private const int MAXIMUM_EMAIL_LENGTH = 150;

    public RegisterRequestValidator()
    {
        RuleFor(request => request.FullName)
            .NotEmpty()
            .MaximumLength(MAXIMUM_FULL_NAME_LENGTH);

        RuleFor(request => request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(MAXIMUM_EMAIL_LENGTH);

        RuleFor(request => request.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"\p{Lu}")
            .Matches(@"\p{Ll}")
            .Matches(@"\p{Nd}")
            .Matches(@"[\p{P}\p{S}]");
    }
}