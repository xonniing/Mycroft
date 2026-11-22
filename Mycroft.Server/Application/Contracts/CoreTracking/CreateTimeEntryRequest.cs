namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record CreateTimeEntryRequest(
    Guid TaskId,
    DateTime? StartTime,
    DateTime? EndTime);