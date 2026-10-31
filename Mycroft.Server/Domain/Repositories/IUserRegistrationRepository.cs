using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Domain.Repositories;

public interface IUserRegistrationRepository
{
    /// <summary>
    /// Persists the personal organization and its user, returning false when an active account already uses the email.
    /// </summary>
    Task<bool> TryCreateAsync(
        Organization organization,
        User user,
        CancellationToken cancellationToken = default);
}