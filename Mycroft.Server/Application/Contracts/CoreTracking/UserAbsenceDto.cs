using Mycroft.Server.Domain.Entities.CoreTracking;

namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record UserAbsenceDto(
    Guid Id,
    DateOnly StartDate,
    DateOnly EndDate,
    AbsenceType AbsenceType,
    DateTime CreatedAt);