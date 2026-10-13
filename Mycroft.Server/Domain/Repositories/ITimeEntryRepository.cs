using Mycroft.Server.Domain.Entities.CoreTracking;

namespace Mycroft.Server.Domain.Repositories;

public interface ITimeEntryRepository
{
    /// <summary>
    /// Adds a time entry after checking interval overlaps and absence dates transactionally.
    /// </summary>
    /// <param name="timeEntry">The validated time entry to add.</param>
    /// <param name="requestedLocalStartDate">The local calendar date of the interval start, resolved by Application.</param>
    /// <param name="requestedLocalEndDate">The local calendar date of the interval end, resolved by Application.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <exception cref="DomainRuleException">The interval overlaps another entry or touches an absence date.</exception>
    Task AddAsync(
        TimeEntry timeEntry,
        DateOnly requestedLocalStartDate,
        DateOnly requestedLocalEndDate,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents a rejected domain rule for a time entry operation.
/// </summary>
public sealed class DomainRuleException(string message) : Exception(message);