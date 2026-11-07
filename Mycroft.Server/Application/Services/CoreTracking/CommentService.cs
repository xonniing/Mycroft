using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.CoreTracking;

public sealed class CommentService(
    ICommentRepository commentRepository,
    ICommentQueryRepository commentQueryRepository,
    IAttachmentRepository attachmentRepository,
    IAttachmentStorage attachmentStorage,
    IActivityFeedRepository activityFeedRepository,
    ICurrentUser currentUser,
    IValidator<CreateCommentRequest> createValidator,
    IValidator<UpdateCommentRequest> updateValidator) : ICommentService
{
    public async Task<CommentDto> CreateAsync(
        Guid taskId,
        CreateCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        CommentActivitySnapshotDto? snapshot = await commentQueryRepository.GetActivitySnapshotAsync(
            taskId,
            currentUser.UserId,
            currentUser.OrganizationId,
            cancellationToken);

        if (snapshot is null)
        {
            throw new KeyNotFoundException("The task or current user does not exist in this organization.");
        }

        DateTime createdAt = DateTime.UtcNow;
        Comment comment = Comment.Create(
            Guid.NewGuid(),
            taskId,
            currentUser.UserId,
            currentUser.OrganizationId,
            request.Content!,
            createdAt);

        ActivityFeedEvent activityFeedEvent = ActivityFeedEvent.Create(
            Guid.NewGuid(),
            currentUser.UserId,
            snapshot.ActorFullName,
            ActivityFeedAction.CommentCreated,
            taskId,
            snapshot.TaskTitle,
            currentUser.OrganizationId,
            createdAt);

        activityFeedRepository.Append(activityFeedEvent);
        await commentRepository.AddAsync(comment, cancellationToken);

        return new CommentDto(
            comment.Id,
            comment.TaskId,
            comment.UserId,
            comment.Content,
            snapshot.ActorFullName,
            comment.CreatedAt);
    }

    public Task<IReadOnlyList<CommentDto>> GetByTaskIdAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        return commentQueryRepository.GetByTaskIdAsync(
            taskId,
            currentUser.OrganizationId,
            cancellationToken);
    }

    public async Task<CommentDto> UpdateAsync(
        Guid commentId,
        UpdateCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        Comment comment = await GetCommentAsync(commentId, cancellationToken);
        comment.EditContent(currentUser.UserId, request.Content!);
        await commentRepository.UpdateAsync(comment, cancellationToken);

        return await commentQueryRepository.GetByIdAsync(
                commentId,
                currentUser.OrganizationId,
                cancellationToken)
            ?? throw new InvalidOperationException("The updated comment could not be read.");
    }

    public async Task DeleteAsync(Guid commentId, CancellationToken cancellationToken = default)
    {
        Comment comment = await GetCommentAsync(commentId, cancellationToken);
        comment.EnsureCanBeDeletedBy(currentUser.UserId);

        IReadOnlyList<Attachment> attachments = await attachmentRepository.GetByCommentIdAsync(
            comment.Id,
            currentUser.OrganizationId,
            cancellationToken);

        foreach (Attachment attachment in attachments)
        {
            await attachmentStorage.DeleteAsync(attachment.GuidName, cancellationToken);
        }

        await commentRepository.DeleteAsync(comment, cancellationToken);
    }

    private async Task<Comment> GetCommentAsync(Guid commentId, CancellationToken cancellationToken)
    {
        return await commentRepository.GetByIdAsync(
                commentId,
                currentUser.OrganizationId,
                cancellationToken)
            ?? throw new KeyNotFoundException("The comment does not exist in this organization.");
    }
}