using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Services.CoreTracking;

public interface IDailyTimeSummaryService
{
    /// <summary>
    /// Gets the authenticated user's summary for a local calendar date.
    /// </summary>
    Task<DailyTimeSummaryDto> GetAsync(
        DateOnly localDate,
        CancellationToken cancellationToken = default);
}