using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Services.CoreTracking;

public interface IMonthlyTimeSummaryService
{
    /// <summary>
    /// Gets the authenticated user's summaries for a local calendar month.
    /// </summary>
    Task<IReadOnlyList<MonthlyTimeSummaryDto>> GetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default);
}