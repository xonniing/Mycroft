using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Validators.CoreTracking;

public sealed class UpdateCommentRequestValidator : AbstractValidator<UpdateCommentRequest>
{
    public UpdateCommentRequestValidator()
    {
        RuleFor(request => request.Content)
            .NotNull();
    }
}