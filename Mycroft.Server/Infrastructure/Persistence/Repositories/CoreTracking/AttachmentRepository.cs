using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.CoreTracking;

internal sealed class AttachmentRepository(MycroftDbContext dbContext) : IAttachmentRepository
{
    /// <inheritdoc />
    public async Task AddAsync(
        Attachment attachment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(attachment);

        if (attachment.TaskId is Guid taskId)
        {
            bool taskExists = await dbContext.Tasks.AnyAsync(
                task => task.Id == taskId && task.OrganizationId == attachment.OrganizationId,
                cancellationToken);

            if (!taskExists)
            {
                throw new InvalidOperationException(
                    "The attachment task does not exist in the specified organization.");
            }
        }
        else if (attachment.CommentId is Guid commentId)
        {
            bool commentExists = await dbContext.Comments.AnyAsync(
                comment => comment.Id == commentId && comment.OrganizationId == attachment.OrganizationId,
                cancellationToken);

            if (!commentExists)
            {
                throw new InvalidOperationException(
                    "The attachment comment does not exist in the specified organization.");
            }
        }
        else
        {
            throw new InvalidOperationException("The attachment must have a valid parent.");
        }

        dbContext.Attachments.Add(attachment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Attachment>> GetByTaskIdAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Attachments
            .AsNoTracking()
            .Where(attachment => attachment.TaskId == taskId
                && attachment.OrganizationId == organizationId)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Attachment>> GetByCommentIdAsync(
        Guid commentId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Attachments
            .AsNoTracking()
            .Where(attachment => attachment.CommentId == commentId
                && attachment.OrganizationId == organizationId)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(
        Attachment attachment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(attachment);

        dbContext.Attachments.Remove(attachment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}