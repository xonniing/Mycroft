using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Workspace;

internal sealed class ProjectReadRepository(IDbConnectionFactory connectionFactory)
    : IProjectReadRepository
{
    private const string GET_PROJECTS_SQL = """
        SELECT Id, Name
        FROM Projects
        WHERE OrganizationId = @OrganizationId
          AND IsDeleted = 0
          AND IsArchived = 0
        ORDER BY Name ASC, Id ASC;
        """;

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<ProjectDto> projects = await connection.QueryAsync<ProjectDto>(
            new CommandDefinition(
                GET_PROJECTS_SQL,
                new { OrganizationId = organizationId },
                cancellationToken: cancellationToken));

        return projects.AsList();
    }
}