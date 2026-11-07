using FluentValidation;
using Microsoft.Extensions.Logging;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.CoreTracking;

public sealed class AttachmentService(
    IAttachmentRepository attachmentRepository,
    IAttachmentContentInspector contentInspector,
    IAttachmentStorage attachmentStorage,
    ICurrentUser currentUser,
    IValidator<UploadAttachmentRequest> validator,
    ILogger<AttachmentService> logger) : IAttachmentService
{
    public async Task<AttachmentDto> UploadAsync(
        UploadAttachmentRequest request,
        CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        if (request.TaskId.HasValue == request.CommentId.HasValue)
        {
            throw new InvalidOperationException("An attachment must have exactly one parent.");
        }

        AttachmentContentInspection inspection = await contentInspector.InspectAsync(
            request.Content,
            cancellationToken);

        string guidName = Guid.NewGuid().ToString("N");
        Attachment attachment = Attachment.Create(
            Guid.NewGuid(),
            guidName,
            request.OriginalName,
            inspection.MimeType,
            inspection.Content.Length,
            currentUser.OrganizationId,
            request.TaskId,
            request.CommentId);

        try
        {
            await attachmentStorage.SaveAsync(guidName, inspection.Content, cancellationToken);
            await attachmentRepository.AddAsync(attachment, cancellationToken);
        }
        catch (Exception persistenceException)
        {
            try
            {
                await attachmentStorage.DeleteAsync(guidName, CancellationToken.None);
            }
            catch (Exception cleanupException)
            {
                logger.LogError(
                    cleanupException,
                    "Failed to remove attachment {AttachmentId} after persistence failure.",
                    attachment.Id);

                throw new InvalidOperationException(
                    "Attachment persistence failed and stored content could not be removed.",
                    new AggregateException(persistenceException, cleanupException));
            }

            throw;
        }

        return new AttachmentDto(
            attachment.Id,
            attachment.OriginalName,
            attachment.MimeType,
            attachment.FileSize,
            attachment.TaskId,
            attachment.CommentId);
    }
}