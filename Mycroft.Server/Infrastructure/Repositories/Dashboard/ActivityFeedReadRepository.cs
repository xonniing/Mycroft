using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Dashboard;
using Mycroft.Server.Application.Ports.Dashboard;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Dashboard;

internal sealed class ActivityFeedReadRepository(IDbConnectionFactory connectionFactory)
    : IActivityFeedReadRepository
{
    private const string GET_RECENT_ACTIVITY_SQL = """
        SELECT TOP (5)
            ActorUserId,
            ActorName,
            [Action] AS Action,
            TaskId,
            TaskTitleSnapshot AS TaskTitle,
            CreatedAt,
            PreviousStatus,
            NewStatus
        FROM ActivityFeedEvents
        WHERE OrganizationId = @OrganizationId
        ORDER BY CreatedAt DESC, Id DESC;
        """;

    public async Task<IReadOnlyList<ActivityItemResponse>> GetRecentActivityAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<ActivityItemResponse> activity = await connection.QueryAsync<ActivityItemResponse>(
            new CommandDefinition(
                GET_RECENT_ACTIVITY_SQL,
                new { OrganizationId = organizationId },
                cancellationToken: cancellationToken));

        return activity.AsList();
    }
}