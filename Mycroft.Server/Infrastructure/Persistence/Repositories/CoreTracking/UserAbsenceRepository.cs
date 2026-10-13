using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.CoreTracking;

internal sealed class UserAbsenceRepository(
    UserTrackingTransactionExecutor transactionExecutor) : IUserAbsenceRepository
{
    /// <summary>
    /// Persists an absence after an inclusive overlap check within the user's tracking transaction.
    /// </summary>
    /// <param name="userAbsence">The validated absence to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <exception cref="DomainRuleException">An existing absence overlaps the requested range.</exception>
    public async Task AddAsync(
        UserAbsence userAbsence,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(userAbsence);

        await transactionExecutor.ExecuteAsync(
            userAbsence.UserId,
            userAbsence.Id,
            async (context, operationId, attemptCancellationToken) =>
            {
                if (operationId != userAbsence.Id)
                {
                    throw new InvalidOperationException(
                        "The operation identifier must match the user absence identifier.");
                }

                bool hasOverlap = await context.UserAbsences.AnyAsync(
                    existing => existing.UserId == userAbsence.UserId
                        && existing.OrganizationId == userAbsence.OrganizationId
                        && existing.StartDate <= userAbsence.EndDate
                        && existing.EndDate >= userAbsence.StartDate,
                    attemptCancellationToken);

                if (hasOverlap)
                {
                    throw new DomainRuleException("User absence overlaps an existing absence for this user.");
                }

                context.UserAbsences.Add(userAbsence);
                return true;
            },
            (context, operationId, attemptCancellationToken) => VerifySucceededAsync(
                context,
                operationId,
                userAbsence.UserId,
                userAbsence.OrganizationId,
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
        return context.UserAbsences
            .AsNoTracking()
            .AnyAsync(
                userAbsence => userAbsence.Id == operationId
                    && userAbsence.UserId == userId
                    && userAbsence.OrganizationId == organizationId,
                cancellationToken);
    }
}