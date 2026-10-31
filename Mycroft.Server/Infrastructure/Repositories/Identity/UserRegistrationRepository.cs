using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Identity;

internal sealed class UserRegistrationRepository(MycroftDbContext dbContext) : IUserRegistrationRepository
{
    public async Task<bool> TryCreateAsync(
        Organization organization,
        User user,
        CancellationToken cancellationToken = default)
    {
        bool activeEmailExists = await dbContext.Users
            .AsNoTracking()
            .AnyAsync(
                existingUser => existingUser.Email == user.Email && !existingUser.IsDeleted,
                cancellationToken);

        if (activeEmailExists)
        {
            return false;
        }

        dbContext.Organizations.Add(organization);
        dbContext.Users.Add(user);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            bool emailWasClaimedConcurrently = await dbContext.Users
                .AsNoTracking()
                .AnyAsync(
                    existingUser => existingUser.Email == user.Email && !existingUser.IsDeleted,
                    cancellationToken);

            if (emailWasClaimedConcurrently)
            {
                return false;
            }

            throw;
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.GetBaseException() is SqlException { Number: 2601 or 2627 };
    }
}