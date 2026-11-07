using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Services.CoreTracking;

public interface IAttachmentService
{
    Task<AttachmentDto> UploadAsync(
        UploadAttachmentRequest request,
        CancellationToken cancellationToken = default);
}