using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Validators.CoreTracking;

public sealed class CreateTimeEntryRequestValidator : AbstractValidator<CreateTimeEntryRequest>
{
    public CreateTimeEntryRequestValidator()
    {
        RuleFor(request => request.TaskId)
            .NotEmpty();

        RuleFor(request => request.StartTime)
            .NotNull()
            .Must(value => !value.HasValue || value.Value != default)
            .WithMessage("StartTime is required.")
            .Must(value => !value.HasValue || value.Value.Kind == DateTimeKind.Unspecified)
            .WithMessage("StartTime must be a local wall-clock value without an offset.");

        RuleFor(request => request.EndTime)
            .NotNull()
            .Must(value => !value.HasValue || value.Value != default)
            .WithMessage("EndTime is required.")
            .Must(value => !value.HasValue || value.Value.Kind == DateTimeKind.Unspecified)
            .WithMessage("EndTime must be a local wall-clock value without an offset.");
    }
}