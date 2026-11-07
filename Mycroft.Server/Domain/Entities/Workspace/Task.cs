namespace Mycroft.Server.Domain.Entities.Workspace;

public sealed class Task
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; }
    public int EstimatedHours { get; private set; }
    public int? ExternalId { get; set; }
    public Guid ProjectId { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid CreatedById { get; set; }
    public Guid? AssigneeId { get; set; }
    public Guid? ReleaseId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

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
}