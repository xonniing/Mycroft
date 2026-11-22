namespace Mycroft.Server.Infrastructure.Repositories.CoreTracking;

internal sealed record TimeTrackingReadRow(
    Guid Id,
    Guid TaskId,
    string TaskTitle,
    DateTime StartTime,
    DateTime EndTime);