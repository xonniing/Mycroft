using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Ports;

public interface ICommentQueryRepository
{
    /// <summary>
    /// Reads a task's comment thread in chronological order for one organization.
    /// </summary>
    Task<IReadOnlyList<CommentDto>> GetByTaskIdAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the actor and task title snapshots required when producing a comment event.
    /// </summary>
    Task<CommentActivitySnapshotDto?> GetActivitySnapshotAsync(
        Guid taskId,
        Guid actorUserId,
        Guid organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads a single comment projection within one organization.
    /// </summary>
    Task<CommentDto?> GetByIdAsync(
        Guid commentId,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}