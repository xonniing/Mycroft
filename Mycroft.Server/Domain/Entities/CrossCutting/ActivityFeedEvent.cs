using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Domain.Entities.CrossCutting;

public sealed class ActivityFeedEvent
{
    public Guid Id { get; private set; }
    public Guid ActorUserId { get; private set; }
    public string ActorNameSnapshot { get; private set; }
    public ActivityFeedAction Action { get; private set; }
    public Guid TaskId { get; private set; }
    public string TaskTitleSnapshot { get; private set; }
    public Guid OrganizationId { get; private set; }
    public WorkspaceTaskStatus? PreviousStatus { get; private set; }
    public WorkspaceTaskStatus? NewStatus { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private ActivityFeedEvent()
    {
        ActorNameSnapshot = string.Empty;
        TaskTitleSnapshot = string.Empty;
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

        Id = id;
        ActorUserId = actorUserId;
        ActorNameSnapshot = actorNameSnapshot;
        Action = action;
        TaskId = taskId;
        TaskTitleSnapshot = taskTitleSnapshot;
        OrganizationId = organizationId;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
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
        WorkspaceTaskStatus? newStatus = null)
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
            createdAt);
    }
}