using Mycroft.Server.Domain.Entities.CoreTracking;

namespace Mycroft.Server.Domain.Repositories;

public interface IAttachmentRepository
{
    /// <summary>
    /// Adds an attachment's metadata.
    /// </summary>
    /// <param name="attachment">The attachment to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task AddAsync(Attachment attachment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a task's attachments for the specified organization.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="organizationId">The organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The task's attachments in the specified organization.</returns>
    Task<IReadOnlyList<Attachment>> GetByTaskIdAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a comment's attachments for the specified organization.
    /// </summary>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="organizationId">The organization identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The comment's attachments in the specified organization.</returns>
    Task<IReadOnlyList<Attachment>> GetByCommentIdAsync(
        Guid commentId,
        Guid organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an attachment's metadata after its stored content has been removed.
    /// </summary>
    /// <param name="attachment">The attachment whose metadata should be deleted.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task DeleteAsync(Attachment attachment, CancellationToken cancellationToken = default);
}