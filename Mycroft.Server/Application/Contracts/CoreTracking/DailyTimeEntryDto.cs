namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record DailyTimeEntryDto(
    Guid Id,
    Guid TaskId,
    string TaskTitle,
    DateTime StartTime,
    DateTime EndTime);