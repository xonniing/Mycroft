using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Identity;

internal sealed class UserAuthenticationRepository(MycroftDbContext dbContext) : IUserAuthenticationRepository
{
    public Task<User?> GetActiveByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(
                user => user.Id == userId && !user.IsDeleted,
                cancellationToken);
    }

    public Task<User?> GetActiveByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(
                user => user.Email == email && !user.IsDeleted,
                cancellationToken);
    }
}