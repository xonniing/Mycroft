using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Validators.CoreTracking;

public sealed class UploadAttachmentRequestValidator : AbstractValidator<UploadAttachmentRequest>
{
    public UploadAttachmentRequestValidator()
    {
        RuleFor(request => request.OriginalName)
            .NotNull();

        RuleFor(request => request.Content)
            .NotNull();
    }
}