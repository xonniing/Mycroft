using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Domain.Entities.CrossCutting;

public sealed class ActivityFeedEvent
{
    private const int MAX_REASON_LENGTH = 255;

    public Guid Id { get; private set; }
    public Guid ActorUserId { get; private set; }
    public string ActorNameSnapshot { get; private set; }
    public ActivityFeedAction Action { get; private set; }
    public Guid TaskId { get; private set; }
    public string TaskTitleSnapshot { get; private set; }
    public Guid OrganizationId { get; private set; }
    public WorkspaceTaskStatus? PreviousStatus { get; private set; }
    public WorkspaceTaskStatus? NewStatus { get; private set; }
    public string? Reason { get; private set; }
    public IReadOnlyList<TaskFieldChange> Changes { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private ActivityFeedEvent()
    {
        ActorNameSnapshot = string.Empty;
        TaskTitleSnapshot = string.Empty;
        Changes = Array.AsReadOnly(Array.Empty<TaskFieldChange>());
    }

    private ActivityFeedEvent(
        Guid id,
        Guid actorUserId,
        string actorNameSnapshot,
        ActivityFeedAction action,
        Guid taskId,
        string taskTitleSnapshot,
        Guid organizationId,
        WorkspaceTaskStatus? previousStatus,
        WorkspaceTaskStatus? newStatus,
        string? reason,
        IReadOnlyList<TaskFieldChange> changes,
        DateTime createdAt)
    {
        if (createdAt.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The instant must be UTC.", nameof(createdAt));
        }

        if (action == ActivityFeedAction.TaskStatusChanged
            && (!previousStatus.HasValue || !newStatus.HasValue))
        {
            throw new ArgumentException("Status changes require both previous and new statuses.");
        }

        if (action == ActivityFeedAction.TaskCreated && !newStatus.HasValue)
        {
            throw new ArgumentException("Task creation events require an initial status.");
        }

        if (reason?.Length > MAX_REASON_LENGTH)
        {
            throw new ArgumentException("The reason cannot exceed 255 characters.", nameof(reason));
        }

        if (action == ActivityFeedAction.TaskCreated
            && newStatus == WorkspaceTaskStatus.Blocked
            && string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("A reason is required when creating a blocked task.", nameof(reason));
        }

        if (action == ActivityFeedAction.TaskUpdated && changes.Count == 0)
        {
            throw new ArgumentException("Task update events require at least one field change.", nameof(changes));
        }

        Id = id;
        ActorUserId = actorUserId;
        ActorNameSnapshot = actorNameSnapshot;
        Action = action;
        TaskId = taskId;
        TaskTitleSnapshot = taskTitleSnapshot;
        OrganizationId = organizationId;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        Reason = reason;
        Changes = Array.AsReadOnly(changes.ToArray());
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Creates an immutable activity event with actor and task title snapshots.
    /// </summary>
    /// <param name="id">The event identifier.</param>
    /// <param name="actorUserId">The actor identifier.</param>
    /// <param name="actorNameSnapshot">The actor's visible name at event time.</param>
    /// <param name="action">The activity action.</param>
    /// <param name="taskId">The affected task identifier.</param>
    /// <param name="taskTitleSnapshot">The task title at event time.</param>
    /// <param name="organizationId">The owning organization identifier.</param>
    /// <param name="createdAt">The event instant in UTC.</param>
    /// <param name="previousStatus">The prior status for a status change.</param>
    /// <param name="newStatus">The new status for a status change.</param>
    /// <param name="reason">The reason associated with a blocked task creation.</param>
    /// <param name="changes">The immutable field changes associated with the event.</param>
    /// <returns>An immutable activity event.</returns>
    public static ActivityFeedEvent Create(
        Guid id,
        Guid actorUserId,
        string actorNameSnapshot,
        ActivityFeedAction action,
        Guid taskId,
        string taskTitleSnapshot,
        Guid organizationId,
        DateTime createdAt,
        WorkspaceTaskStatus? previousStatus = null,
        WorkspaceTaskStatus? newStatus = null,
        string? reason = null,
        IEnumerable<TaskFieldChange>? changes = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorNameSnapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(taskTitleSnapshot);

        if (!Enum.IsDefined(action))
        {
            throw new ArgumentOutOfRangeException(nameof(action));
        }

        return new ActivityFeedEvent(
            id,
            actorUserId,
            actorNameSnapshot,
            action,
            taskId,
            taskTitleSnapshot,
            organizationId,
            previousStatus,
            newStatus,
            reason,
            Array.AsReadOnly(changes?.ToArray() ?? []),
            createdAt);
    }
}