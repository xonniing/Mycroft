using Mycroft.Server.Domain.Entities.CoreTracking;

namespace Mycroft.Server.Domain.Repositories;

public interface IUserAbsenceRepository
{
    /// <summary>
    /// Adds a user absence after an inclusive overlap check for the same user and organization.
    /// </summary>
    /// <param name="userAbsence">The validated absence to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <exception cref="DomainRuleException">An existing absence overlaps the requested range.</exception>
    Task AddAsync(UserAbsence userAbsence, CancellationToken cancellationToken = default);
}