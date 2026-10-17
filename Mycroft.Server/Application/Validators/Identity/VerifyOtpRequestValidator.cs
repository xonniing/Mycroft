using FluentValidation;
using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Validators.Identity;

public sealed class VerifyOtpRequestValidator : AbstractValidator<VerifyOtpRequest>
{
    public VerifyOtpRequestValidator()
    {
        RuleFor(request => request.ChallengeId)
            .NotEmpty();

        RuleFor(request => request.Code)
            .NotEmpty()
            .Length(6)
            .Matches("^[0-9]{6}$");
    }
}