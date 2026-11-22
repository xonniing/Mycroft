namespace Mycroft.Server.Infrastructure.Repositories.CoreTracking;

internal sealed record MonthlyTimeTrackingIntervalReadRow(DateTime StartTime, DateTime EndTime);

internal sealed record MonthlyTimeTrackingAbsenceReadRow(DateTime StartDate, DateTime EndDate);