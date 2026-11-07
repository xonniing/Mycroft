using Mycroft.Server.Domain.Entities.CoreTracking;

namespace Mycroft.Server.Domain.Repositories;

public interface ICommentRepository
{
    /// <summary>
    /// Adds a comment.
    /// </summary>
    /// <param name="comment">The validated comment to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task AddAsync(Comment comment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a comment after its author has been authorized by the domain entity.
    /// </summary>
    /// <param name="comment">The comment with its updated content.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task UpdateAsync(Comment comment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a comment within its organization for an authorized command.
    /// </summary>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="organizationId">The organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tracked comment if it belongs to the organization; otherwise null.</returns>
    Task<Comment?> GetByIdAsync(
        Guid commentId,
        Guid organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a comment after its author has been authorized by the domain entity.
    /// </summary>
    /// <param name="comment">The comment whose deletion was authorized.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task DeleteAsync(Comment comment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a task's comments from oldest to newest by creation time.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task's comments in chronological order.</returns>
    Task<IReadOnlyList<Comment>> GetByTaskIdAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}