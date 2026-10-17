using FluentValidation;
using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Validators.Identity;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(150);

        RuleFor(request => request.Password)
            .NotEmpty();
    }
}