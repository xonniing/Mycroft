using FluentValidation;
using Mycroft.Server.Application.Contracts.Calendar;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Validators.Calendar;

public sealed class CalendarTasksRequestValidator : AbstractValidator<CalendarTasksRequest>
{
    public CalendarTasksRequestValidator()
    {
        RuleFor(request => request.StartDate)
            .Must(startDate => startDate != default);

        RuleFor(request => request.EndDate)
            .Must(endDate => endDate != default)
            .Must((request, endDate) => request.StartDate == default
                || endDate.Date >= request.StartDate.Date);

        RuleFor(request => request.Status)
            .Must(BeValidStatus)
            .When(request => !string.IsNullOrWhiteSpace(request.Status));
    }

    private static bool BeValidStatus(string? status)
    {
        return Enum.TryParse(status, ignoreCase: true, out WorkspaceTaskStatus parsedStatus)
            && Enum.IsDefined(parsedStatus);
    }
}