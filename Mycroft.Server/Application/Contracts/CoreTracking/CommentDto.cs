namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record CommentDto(
    Guid Id,
    Guid TaskId,
    Guid UserId,
    string Content,
    string FullName,
    DateTime CreatedAt);