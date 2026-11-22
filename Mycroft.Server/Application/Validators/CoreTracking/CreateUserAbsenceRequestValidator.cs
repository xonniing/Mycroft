using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Validators.CoreTracking;

public sealed class CreateUserAbsenceRequestValidator : AbstractValidator<CreateUserAbsenceRequest>
{
    public CreateUserAbsenceRequestValidator()
    {
        RuleFor(request => request.StartDate)
            .NotEqual(default(DateOnly));

        RuleFor(request => request.EndDate)
            .NotEqual(default(DateOnly));

        RuleFor(request => request.AbsenceType)
            .IsInEnum();
    }
}