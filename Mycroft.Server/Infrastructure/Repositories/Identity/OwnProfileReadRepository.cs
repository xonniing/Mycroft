using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Identity;

internal sealed class OwnProfileReadRepository(IDbConnectionFactory connectionFactory)
    : IOwnProfileReadRepository
{
    private const string GET_OWN_PROFILE_SQL = """
        SELECT FullName, Email
        FROM Users
        WHERE Id = @UserId
            AND OrganizationId = @OrganizationId
            AND IsDeleted = 0
        """;

    public async Task<OwnProfileResponse?> GetByIdAsync(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        CommandDefinition command = BuildGetByIdCommand(userId, organizationId, cancellationToken);
        using DbConnection connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<OwnProfileResponse>(command);
    }

    internal static CommandDefinition BuildGetByIdCommand(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return new CommandDefinition(
            GET_OWN_PROFILE_SQL,
            new { UserId = userId, OrganizationId = organizationId },
            cancellationToken: cancellationToken);
    }
}