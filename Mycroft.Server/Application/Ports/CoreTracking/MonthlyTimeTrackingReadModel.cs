namespace Mycroft.Server.Application.Ports.CoreTracking;

public sealed record MonthlyTimeTrackingReadModel(
    IReadOnlyList<TimeTrackingInterval> Entries,
    IReadOnlyList<TimeTrackingAbsenceRange> Absences);

public sealed record TimeTrackingInterval(DateTime StartTime, DateTime EndTime);

public sealed record TimeTrackingAbsenceRange(DateOnly StartDate, DateOnly EndDate);