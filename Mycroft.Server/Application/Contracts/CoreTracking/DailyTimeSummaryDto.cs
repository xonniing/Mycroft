namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record DailyTimeSummaryDto(
    DateOnly LocalDate,
    int TotalMinutes,
    bool IsJustified,
    UserAbsenceDto? Absence,
    IReadOnlyList<DailyTimeEntryDto> Entries);