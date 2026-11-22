namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record MonthlyTimeSummaryDto(
    DateOnly LocalDate,
    int TotalMinutes,
    bool IsJustified);