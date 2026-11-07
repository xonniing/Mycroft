using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Validators.CoreTracking;

public sealed class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentRequestValidator()
    {
        RuleFor(request => request.Content)
            .NotNull();
    }
}