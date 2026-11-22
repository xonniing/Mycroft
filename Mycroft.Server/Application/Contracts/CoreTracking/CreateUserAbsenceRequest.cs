using Mycroft.Server.Domain.Entities.CoreTracking;

namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record CreateUserAbsenceRequest(
    DateOnly StartDate,
    DateOnly EndDate,
    AbsenceType AbsenceType);