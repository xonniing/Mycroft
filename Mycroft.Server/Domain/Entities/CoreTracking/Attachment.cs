namespace Mycroft.Server.Domain.Entities.CoreTracking;

public sealed class Attachment
{
    public Guid Id { get; }
    public string GuidName { get; }
    public string OriginalName { get; }
    public string MimeType { get; }
    public int FileSize { get; }
    public Guid OrganizationId { get; }
    public Guid? TaskId { get; }
    public Guid? CommentId { get; }

    private Attachment(
        Guid id,
        string guidName,
        string originalName,
        string mimeType,
        int fileSize,
        Guid organizationId,
        Guid? taskId,
        Guid? commentId)
    {
        if (taskId.HasValue == commentId.HasValue)
        {
            throw new ArgumentException("An attachment must have exactly one parent.");
        }

        Id = id;
        GuidName = guidName;
        OriginalName = originalName;
        MimeType = mimeType;
        FileSize = fileSize;
        OrganizationId = organizationId;
        TaskId = taskId;
        CommentId = commentId;
    }

    /// <summary>
    /// Creates an attachment linked to exactly one task or comment.
    /// </summary>
    /// <param name="id">The attachment identifier.</param>
    /// <param name="guidName">The logical identifier of the file in the configured volume.</param>
    /// <param name="originalName">The original file name for display.</param>
    /// <param name="mimeType">The MIME type recorded for the attachment.</param>
    /// <param name="fileSize">The file size in bytes.</param>
    /// <param name="organizationId">The owning organization identifier.</param>
    /// <param name="taskId">The task parent identifier, or null.</param>
    /// <param name="commentId">The comment parent identifier, or null.</param>
    /// <returns>An attachment with a single parent.</returns>
    public static Attachment Create(
        Guid id,
        string guidName,
        string originalName,
        string mimeType,
        int fileSize,
        Guid organizationId,
        Guid? taskId,
        Guid? commentId)
    {
        return new Attachment(
            id,
            guidName,
            originalName,
            mimeType,
            fileSize,
            organizationId,
            taskId,
            commentId);
    }
}