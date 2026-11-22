namespace Mycroft.Server.Infrastructure.Repositories.CoreTracking;

internal sealed record UserAbsenceReadRow(
    Guid Id,
    DateTime StartDate,
    DateTime EndDate,
    byte AbsenceType,
    DateTime CreatedAt);