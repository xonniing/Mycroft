namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record AttachmentDto(
    Guid Id,
    string OriginalName,
    string MimeType,
    int FileSize,
    Guid? TaskId,
    Guid? CommentId);