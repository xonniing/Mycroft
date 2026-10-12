namespace Mycroft.Server.Domain.Entities.CoreTracking;

public sealed class UserAbsence
{
    public Guid Id { get; }
    public Guid UserId { get; }
    public Guid OrganizationId { get; }
    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }
    public AbsenceType AbsenceType { get; }
    public DateTime CreatedAt { get; }

    private UserAbsence(
        Guid id,
        Guid userId,
        Guid organizationId,
        DateOnly startDate,
        DateOnly endDate,
        AbsenceType absenceType,
        DateTime createdAt)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("End date must be on or after start date.", nameof(endDate));
        }

        if (!Enum.IsDefined(absenceType))
        {
            throw new ArgumentOutOfRangeException(nameof(absenceType));
        }

        EnsureUtc(createdAt, nameof(createdAt));

        Id = id;
        UserId = userId;
        OrganizationId = organizationId;
        StartDate = startDate;
        EndDate = endDate;
        AbsenceType = absenceType;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Creates an immutable absence covering every date from start through end, inclusively.
    /// </summary>
    /// <param name="id">The absence identifier.</param>
    /// <param name="userId">The identifier of the user with the absence.</param>
    /// <param name="organizationId">The owning organization identifier.</param>
    /// <param name="startDate">The first included date of the absence.</param>
    /// <param name="endDate">The last included date of the absence.</param>
    /// <param name="absenceType">The approved absence type.</param>
    /// <param name="utcNow">The UTC instant used as the creation time.</param>
    /// <returns>A valid immutable user absence.</returns>
    public static UserAbsence Create(
        Guid id,
        Guid userId,
        Guid organizationId,
        DateOnly startDate,
        DateOnly endDate,
        AbsenceType absenceType,
        DateTime utcNow)
    {
        return new UserAbsence(
            id,
            userId,
            organizationId,
            startDate,
            endDate,
            absenceType,
            utcNow);
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The instant must be UTC.", parameterName);
        }
    }
}