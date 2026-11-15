using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Domain.Entities.Workspace;

public sealed class Task
{
    private const int MAX_BLOCKED_COMMENT_LENGTH = 255;

    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; private set; } = TaskStatus.ToDo;
    public string? BlockedReason { get; private set; }
    public int EstimatedHours { get; private set; }
    public int? ExternalId { get; set; }
    public Guid ProjectId { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid CreatedById { get; set; }
    public Guid? AssigneeId { get; set; }
    public Guid? ReleaseId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; private set; }
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Marks the task as deleted without removing it.
    /// </summary>
    public void MarkAsDeleted()
    {
        if (IsDeleted && DeletedAt.HasValue)
        {
            return;
        }

        DeletedAt = DateTime.UtcNow;
        IsDeleted = true;
    }

    /// <summary>
    /// Sets the status selected when this task is created.
    /// </summary>
    /// <param name="status">The initial task status.</param>
    public void SetInitialStatus(TaskStatus status, string? blockedReason = null)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status));
        }

        if (status == TaskStatus.Blocked && blockedReason is not null)
        {
            ValidateBlockedReason(blockedReason);
        }

        Status = status;
        BlockedReason = status == TaskStatus.Blocked ? blockedReason : null;
        ClosedAt = status == TaskStatus.Done ? DateTime.UtcNow : null;
    }

    /// <summary>
    /// Restores this task when requested by its creator within the 30-day recovery window.
    /// </summary>
    /// <param name="actorId">The identifier of the user requesting restoration.</param>
    /// <param name="currentUtcTime">The current UTC time used to evaluate the recovery window.</param>
    /// <exception cref="DomainRuleException">The task is not deleted, the actor is not its creator, or the recovery window has expired.</exception>
    public void Restore(Guid actorId, DateTime currentUtcTime)
    {
        if (actorId != CreatedById)
        {
            throw new DomainRuleException("Only the task creator can restore it.");
        }

        if (!IsDeleted || DeletedAt is not DateTime deletedAt)
        {
            throw new DomainRuleException("Task is not available for restoration.");
        }

        if (currentUtcTime > deletedAt.AddDays(30))
        {
            throw new DomainRuleException("Task restoration period has expired.");
        }

        IsDeleted = false;
        DeletedAt = null;
    }

    /// <summary>
    /// Changes the task status when the requested transition is allowed.
    /// </summary>
    /// <param name="newStatus">The status to transition to.</param>
    /// <param name="comment">The required reason when transitioning to Blocked.</param>
    /// <exception cref="DomainRuleException">The transition or blocking comment is invalid.</exception>
    public void TransitionTo(TaskStatus newStatus, string? comment = null)
    {
        if (!IsTransitionAllowed(Status, newStatus))
        {
            throw new DomainRuleException($"Task cannot transition from {Status} to {newStatus}.");
        }

        if (newStatus == TaskStatus.Blocked)
        {
            ValidateBlockedReason(comment);
        }

        Status = newStatus;
        BlockedReason = newStatus == TaskStatus.Blocked ? comment : null;
        if (newStatus == TaskStatus.Done)
        {
            ClosedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Sets the positive estimated effort for this task.
    /// </summary>
    /// <param name="estimatedHours">The estimated effort in whole hours.</param>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public void SetEstimatedHours(int estimatedHours)
    {
        if (estimatedHours <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(estimatedHours),
                "Estimated hours must be greater than zero.");
        }

        EstimatedHours = estimatedHours;
    }

    /// <summary>
    /// Reschedules an existing due date to another local calendar day while preserving its time.
    /// </summary>
    /// <param name="targetDate">The destination calendar day.</param>
    /// <returns>The effective due-date change, or an empty list when the day is unchanged.</returns>
    /// <exception cref="DomainRuleException">The task does not have a due date.</exception>
    public IReadOnlyList<TaskFieldChange> RescheduleDueDate(DateTime targetDate)
    {
        if (DueDate is not DateTime currentDueDate)
        {
            throw new DomainRuleException("A task without a due date cannot be rescheduled from the calendar.");
        }

        DateTime rescheduledDueDate = targetDate.Date.Add(currentDueDate.TimeOfDay);
        if (currentDueDate == rescheduledDueDate)
        {
            return Array.Empty<TaskFieldChange>();
        }

        TaskFieldChange change = new(nameof(DueDate), currentDueDate, rescheduledDueDate);
        DueDate = rescheduledDueDate;
        return Array.AsReadOnly([change]);
    }

    /// <summary>
    /// Updates the editable task fields and returns only effective field changes.
    /// </summary>
    /// <param name="title">The new task title.</param>
    /// <param name="description">The new task description.</param>
    /// <param name="estimatedHours">The new positive estimate in whole hours.</param>
    /// <param name="projectId">The new project identifier.</param>
    /// <param name="status">The requested task status.</param>
    /// <param name="blockedReason">The current reason when the requested status is Blocked.</param>
    /// <returns>The immutable field changes, or an empty list when no fields changed.</returns>
    /// <exception cref="DomainRuleException">The requested status transition or blocked reason is invalid.</exception>
    public IReadOnlyList<TaskFieldChange> UpdateEditableFields(
        string title,
        string? description,
        int estimatedHours,
        Guid projectId,
        TaskStatus status,
        string? blockedReason,
        DateTime? dueDate)
    {
        ArgumentNullException.ThrowIfNull(title);
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status));
        }

        if (estimatedHours <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(estimatedHours),
                "Estimated hours must be greater than zero.");
        }

        if (status == TaskStatus.Blocked)
        {
            ValidateBlockedReason(blockedReason);
        }

        if (status != Status && !IsTransitionAllowed(Status, status))
        {
            throw new DomainRuleException($"Task cannot transition from {Status} to {status}.");
        }

        string? newBlockedReason = status == TaskStatus.Blocked ? blockedReason : null;
        List<TaskFieldChange> changes = [];
        AddChange(changes, nameof(Title), Title, title, StringComparer.Ordinal.Equals(Title, title));
        AddChange(changes, nameof(Description), Description, description,
            StringComparer.Ordinal.Equals(Description, description));
        AddChange(changes, nameof(EstimatedHours), EstimatedHours, estimatedHours,
            EstimatedHours == estimatedHours);
        AddChange(changes, nameof(ProjectId), ProjectId, projectId, ProjectId == projectId);
        AddChange(changes, nameof(Status), Status, status, Status == status);
        AddChange(changes, nameof(BlockedReason), BlockedReason, newBlockedReason,
            StringComparer.Ordinal.Equals(BlockedReason, newBlockedReason));
        AddChange(changes, nameof(DueDate), DueDate, dueDate, DueDate == dueDate);

        if (changes.Count == 0)
        {
            return Array.Empty<TaskFieldChange>();
        }

        if (status != Status)
        {
            TransitionTo(status, blockedReason);
        }
        else if (Status == TaskStatus.Blocked)
        {
            BlockedReason = newBlockedReason;
        }

        Title = title;
        Description = description;
        SetEstimatedHours(estimatedHours);
        ProjectId = projectId;
        DueDate = dueDate;

        return Array.AsReadOnly(changes.ToArray());
    }

    private static bool IsTransitionAllowed(TaskStatus currentStatus, TaskStatus newStatus)
    {
        if (newStatus == TaskStatus.Blocked)
        {
            return currentStatus is TaskStatus.ToDo or TaskStatus.InProgress or TaskStatus.InReview;
        }

        return currentStatus switch
        {
            TaskStatus.ToDo => newStatus == TaskStatus.InProgress,
            TaskStatus.InProgress => newStatus is TaskStatus.ToDo or TaskStatus.InReview,
            TaskStatus.InReview => newStatus is TaskStatus.InProgress or TaskStatus.Done,
            TaskStatus.Blocked => newStatus is TaskStatus.ToDo or TaskStatus.InProgress,
            _ => false
        };
    }

    private static void ValidateBlockedReason(string? reason)
    {
        if (string.IsNullOrWhiteSpace(reason) || reason.Length > MAX_BLOCKED_COMMENT_LENGTH)
        {
            throw new DomainRuleException(
                $"A reason is required when blocking a task and cannot exceed {MAX_BLOCKED_COMMENT_LENGTH} characters.");
        }
    }

    private static void AddChange(
        ICollection<TaskFieldChange> changes,
        string field,
        object? previousValue,
        object? newValue,
        bool unchanged)
    {
        if (!unchanged)
        {
            changes.Add(new TaskFieldChange(field, previousValue, newValue));
        }
    }
}