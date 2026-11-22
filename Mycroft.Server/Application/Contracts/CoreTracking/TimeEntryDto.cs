namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record TimeEntryDto(
    Guid Id,
    Guid TaskId,
    DateTime StartTime,
    DateTime EndTime,
    int DurationMinutes,
    DateTime CreatedAt);