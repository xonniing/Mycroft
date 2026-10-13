namespace Mycroft.Server.Domain.Entities.CoreTracking;

public sealed class TimeEntry
{
    public Guid Id { get; }
    public Guid TaskId { get; }
    public Guid UserId { get; }
    public Guid OrganizationId { get; }
    public DateTime StartTime { get; }
    public DateTime EndTime { get; }
    public int DurationMinutes { get; }
    public DateTime CreatedAt { get; }

    private TimeEntry(
        Guid id,
        Guid taskId,
        Guid userId,
        Guid organizationId,
        DateTime startTime,
        DateTime endTime,
        DateTime createdAt)
    {
        EnsureUtc(startTime, nameof(startTime));
        EnsureUtc(endTime, nameof(endTime));
        EnsureUtc(createdAt, "utcNow");

        if (endTime <= startTime)
        {
            throw new ArgumentException("End time must be later than start time.", nameof(endTime));
        }

        if (startTime > createdAt || endTime > createdAt)
        {
            throw new ArgumentException("Time entries cannot contain future instants.");
        }

        Id = id;
        TaskId = taskId;
        UserId = userId;
        OrganizationId = organizationId;
        StartTime = startTime;
        EndTime = endTime;
        DurationMinutes = checked((int)((endTime - startTime).Ticks / TimeSpan.TicksPerMinute));
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Creates an immutable time entry from UTC instants.
    /// </summary>
    /// <param name="id">The time entry identifier.</param>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="userId">The user identifier.</param>
    /// <param name="organizationId">The organization identifier.</param>
    /// <param name="startTime">The UTC start instant.</param>
    /// <param name="endTime">The UTC end instant.</param>
    /// <param name="utcNow">The current UTC instant used to reject future entries and set creation time.</param>
    /// <returns>A valid immutable time entry.</returns>
    public static TimeEntry Create(
        Guid id,
        Guid taskId,
        Guid userId,
        Guid organizationId,
        DateTime startTime,
        DateTime endTime,
        DateTime utcNow)
    {
        return new TimeEntry(id, taskId, userId, organizationId, startTime, endTime, utcNow);
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The instant must be UTC.", parameterName);
        }
    }
}