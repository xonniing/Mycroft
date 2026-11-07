using FluentValidation;
using Mycroft.Server.Application.Contracts.Tasks;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Validators.Tasks;

public sealed class TaskFilterRequestValidator : AbstractValidator<TaskFilterRequest>
{
    private static readonly string[] ALLOWED_SORT_FIELDS =
    [
        TaskFilterRequest.TITLE_SORT,
        TaskFilterRequest.STATUS_SORT,
        TaskFilterRequest.ESTIMATED_HOURS_SORT,
        TaskFilterRequest.DUE_DATE_SORT
    ];

    public TaskFilterRequestValidator()
    {
        RuleFor(request => request.Status)
            .Must(BeValidStatus)
            .When(request => request.Status is not null);

        RuleFor(request => request.Page)
            .GreaterThan(0);

        RuleFor(request => request.PageSize)
            .InclusiveBetween(1, 50);

        RuleFor(request => request.SortBy)
            .Must(sortBy => ALLOWED_SORT_FIELDS.Contains(sortBy, StringComparer.OrdinalIgnoreCase));

        RuleFor(request => request.SortDirection)
            .Must(direction => direction.Equals("asc", StringComparison.OrdinalIgnoreCase)
                || direction.Equals("desc", StringComparison.OrdinalIgnoreCase));
    }

    private static bool BeValidStatus(string? status)
    {
        return Enum.TryParse(status, ignoreCase: true, out WorkspaceTaskStatus parsedStatus)
            && Enum.IsDefined(parsedStatus);
    }
}