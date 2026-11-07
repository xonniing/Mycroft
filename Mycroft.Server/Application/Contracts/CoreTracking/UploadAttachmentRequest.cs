namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record UploadAttachmentRequest(
    Guid? TaskId,
    Guid? CommentId,
    string OriginalName,
    Stream Content);