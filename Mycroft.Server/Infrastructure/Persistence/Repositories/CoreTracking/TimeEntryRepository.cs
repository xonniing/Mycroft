using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.CoreTracking;

internal sealed class TimeEntryRepository(
    UserTrackingTransactionExecutor transactionExecutor) : ITimeEntryRepository
{
    /// <summary>
    /// Persists an immutable time entry after transactional overlap and absence checks.
    /// </summary>
    /// <param name="timeEntry">The validated time entry to add.</param>
    /// <param name="requestedLocalStartDate">The local calendar date of the interval start.</param>
    /// <param name="requestedLocalEndDate">The local calendar date of the interval end.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task AddAsync(
        TimeEntry timeEntry,
        DateOnly requestedLocalStartDate,
        DateOnly requestedLocalEndDate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(timeEntry);

        await transactionExecutor.ExecuteAsync(
            timeEntry.UserId,
            timeEntry.Id,
            async (context, operationId, attemptCancellationToken) =>
            {
                if (operationId != timeEntry.Id)
                {
                    throw new InvalidOperationException("The operation identifier must match the time entry identifier.");
                }

                bool hasOverlap = await context.TimeEntries.AnyAsync(
                    existing => existing.UserId == timeEntry.UserId
                        && existing.OrganizationId == timeEntry.OrganizationId
                        && existing.StartTime < timeEntry.EndTime
                        && existing.EndTime > timeEntry.StartTime,
                    attemptCancellationToken);

                if (hasOverlap)
                {
                    throw new DomainRuleException("Time entry overlaps an existing entry for this user.");
                }

                bool touchesAbsence = await context.UserAbsences.AnyAsync(
                    absence => absence.UserId == timeEntry.UserId
                        && absence.OrganizationId == timeEntry.OrganizationId
                        && absence.StartDate <= requestedLocalEndDate
                        && absence.EndDate >= requestedLocalStartDate,
                    attemptCancellationToken);

                if (touchesAbsence)
                {
                    throw new DomainRuleException("Time entry touches a date covered by a user absence.");
                }

                context.TimeEntries.Add(timeEntry);
                return true;
            },
            (context, operationId, attemptCancellationToken) => VerifySucceededAsync(
                context,
                operationId,
                timeEntry.UserId,
                timeEntry.OrganizationId,
                attemptCancellationToken),
            cancellationToken);
    }

    private static Task<bool> VerifySucceededAsync(
        MycroftDbContext context,
        Guid operationId,
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        return context.TimeEntries
            .AsNoTracking()
            .AnyAsync(
                timeEntry => timeEntry.Id == operationId
                    && timeEntry.UserId == userId
                    && timeEntry.OrganizationId == organizationId,
                cancellationToken);
    }
}