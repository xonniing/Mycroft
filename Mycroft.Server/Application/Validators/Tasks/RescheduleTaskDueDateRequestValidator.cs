using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;

namespace Mycroft.Server.Application.Validators.Tasks;

public sealed class RescheduleTaskDueDateRequestValidator : AbstractValidator<RescheduleTaskDueDateRequest>
{
    public RescheduleTaskDueDateRequestValidator()
    {
        RuleFor(request => request.DueDate)
            .NotEmpty();
    }
}