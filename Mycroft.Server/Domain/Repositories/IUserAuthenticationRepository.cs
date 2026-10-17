using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Domain.Repositories;

public interface IUserAuthenticationRepository
{
    Task<User?> GetActiveByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<User?> GetActiveByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);
}