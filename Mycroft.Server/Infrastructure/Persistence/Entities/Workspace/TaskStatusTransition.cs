using Mycroft.Server.Domain.Entities.CrossCutting;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Infrastructure.Persistence.Entities.Workspace;

internal sealed class TaskStatusTransition
{
    private const int MAX_REASON_LENGTH = 255;
    private const int MAX_ACTOR_NAME_LENGTH = 150;
    private const int MAX_TASK_TITLE_LENGTH = 255;

    public Guid Id { get; private set; }
    public Guid TaskId { get; private set; }
    public Guid OrganizationId { get; private set; }
    public WorkspaceTaskStatus PreviousStatus { get; private set; }
    public WorkspaceTaskStatus NewStatus { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Guid ActorUserId { get; private set; }
    public string ActorNameSnapshot { get; private set; } = string.Empty;
    public string TaskTitleSnapshot { get; private set; } = string.Empty;
    public string? Reason { get; private set; }
    public IReadOnlyList<TaskFieldChange>? Changes { get; private set; }

    private TaskStatusTransition()
    {
    }

    public static TaskStatusTransition Create(
        Guid id,
        Guid taskId,
        Guid organizationId,
        WorkspaceTaskStatus previousStatus,
        WorkspaceTaskStatus newStatus,
        DateTime createdAt,
        Guid actorUserId,
        string actorNameSnapshot,
        string taskTitleSnapshot,
        string? reason,
        IEnumerable<TaskFieldChange>? changes = null)
    {
        if (!Enum.IsDefined(previousStatus))
        {
            throw new ArgumentOutOfRangeException(nameof(previousStatus));
        }

        if (!Enum.IsDefined(newStatus))
        {
            throw new ArgumentOutOfRangeException(nameof(newStatus));
        }

        if (createdAt.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The instant must be UTC.", nameof(createdAt));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(actorNameSnapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(taskTitleSnapshot);

        if (actorNameSnapshot.Length > MAX_ACTOR_NAME_LENGTH)
        {
            throw new ArgumentException("The actor name exceeds the allowed length.", nameof(actorNameSnapshot));
        }

        if (taskTitleSnapshot.Length > MAX_TASK_TITLE_LENGTH)
        {
            throw new ArgumentException("The task title exceeds the allowed length.", nameof(taskTitleSnapshot));
        }

        if (reason?.Length > MAX_REASON_LENGTH)
        {
            throw new ArgumentException("The reason cannot exceed 255 characters.", nameof(reason));
        }

        if (newStatus == WorkspaceTaskStatus.Blocked && string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("A reason is required when blocking a task.", nameof(reason));
        }

        return new TaskStatusTransition
        {
            Id = id,
            TaskId = taskId,
            OrganizationId = organizationId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            CreatedAt = createdAt,
            ActorUserId = actorUserId,
            ActorNameSnapshot = actorNameSnapshot,
            TaskTitleSnapshot = taskTitleSnapshot,
            Reason = reason,
            Changes = changes is null ? null : Array.AsReadOnly(changes.ToArray())
        };
    }
}