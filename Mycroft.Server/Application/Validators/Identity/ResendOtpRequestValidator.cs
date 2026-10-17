using FluentValidation;
using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Validators.Identity;

public sealed class ResendOtpRequestValidator : AbstractValidator<ResendOtpRequest>
{
    public ResendOtpRequestValidator()
    {
        RuleFor(request => request.ChallengeId)
            .NotEmpty();
    }
}