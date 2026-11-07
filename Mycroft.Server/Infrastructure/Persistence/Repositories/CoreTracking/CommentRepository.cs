using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.CoreTracking;

internal sealed class CommentRepository(MycroftDbContext dbContext) : ICommentRepository
{
    /// <inheritdoc />
    public async Task AddAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(comment);
        dbContext.Comments.Add(comment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(comment);
        dbContext.Comments.Update(comment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Comment?> GetByIdAsync(
        Guid commentId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Comments.FirstOrDefaultAsync(
            comment => comment.Id == commentId && comment.OrganizationId == organizationId,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(comment);

        List<Attachment> attachments = await dbContext.Attachments
            .Where(attachment => attachment.CommentId == comment.Id
                && attachment.OrganizationId == comment.OrganizationId)
            .ToListAsync(cancellationToken);

        dbContext.Attachments.RemoveRange(attachments);
        dbContext.Comments.Remove(comment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Comment>> GetByTaskIdAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Comments
            .AsNoTracking()
            .Where(comment => comment.TaskId == taskId && comment.OrganizationId == organizationId)
            .OrderBy(comment => comment.CreatedAt)
            .ThenBy(comment => comment.Id)
            .ToListAsync(cancellationToken);
    }
}