namespace Mycroft.Server.Domain.Entities.CoreTracking;

public sealed class Comment
{
    public Guid Id { get; }
    public Guid TaskId { get; }
    public Guid UserId { get; }
    public Guid OrganizationId { get; }
    public string Content { get; private set; }
    public DateTime CreatedAt { get; }

    private Comment(
        Guid id,
        Guid taskId,
        Guid userId,
        Guid organizationId,
        string content,
        DateTime createdAt)
    {
        EnsureUtc(createdAt, nameof(createdAt));

        Id = id;
        TaskId = taskId;
        UserId = userId;
        OrganizationId = organizationId;
        Content = content;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Crea un comentario con autoría inmutable y fecha de creación UTC.
    /// </summary>
    /// <param name="id">Identificador del comentario.</param>
    /// <param name="taskId">Identificador de la tarea comentada.</param>
    /// <param name="userId">Identificador del autor.</param>
    /// <param name="organizationId">Identificador de la organización.</param>
    /// <param name="content">Contenido inicial del comentario.</param>
    /// <param name="utcNow">Instante UTC usado como fecha de creación.</param>
    /// <returns>Un comentario con su autoría y fecha asignadas.</returns>
    public static Comment Create(
        Guid id,
        Guid taskId,
        Guid userId,
        Guid organizationId,
        string content,
        DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(content);
        return new Comment(id, taskId, userId, organizationId, content, utcNow);
    }

    /// <summary>
    /// Actualiza el contenido si el actor es el autor del comentario.
    /// </summary>
    /// <param name="actorUserId">Identificador del usuario que realiza la edición.</param>
    /// <param name="content">Nuevo contenido del comentario.</param>
    public void EditContent(Guid actorUserId, string content)
    {
        EnsureAuthor(actorUserId);
        ArgumentNullException.ThrowIfNull(content);
        Content = content;
    }

    /// <summary>
    /// Verifica que el actor sea el autor antes de eliminar el comentario.
    /// </summary>
    /// <param name="actorUserId">Identificador del usuario que solicita la eliminación.</param>
    public void EnsureCanBeDeletedBy(Guid actorUserId)
    {
        EnsureAuthor(actorUserId);
    }

    private void EnsureAuthor(Guid actorUserId)
    {
        if (actorUserId != UserId)
        {
            throw new CommentOwnershipException();
        }
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The instant must be UTC.", parameterName);
        }
    }
}

public sealed class CommentOwnershipException() : Exception("Only the comment author can modify or delete it.");