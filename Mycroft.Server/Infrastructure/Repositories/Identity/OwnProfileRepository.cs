using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Identity;

internal sealed class OwnProfileRepository(MycroftDbContext dbContext) : IOwnProfileRepository
{
    public async Task<bool> UpdateFullNameAsync(
        Guid userId,
        Guid organizationId,
        string fullName,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A user identifier is required.", nameof(userId));
        }

        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("An organization identifier is required.", nameof(organizationId));
        }

        User? user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == userId
                && candidate.OrganizationId == organizationId
                && !candidate.IsDeleted,
            cancellationToken);

        if (user is null)
        {
            return false;
        }

        user.ChangeFullName(fullName);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}