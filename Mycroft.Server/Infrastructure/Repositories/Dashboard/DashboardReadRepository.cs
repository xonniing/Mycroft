using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Dashboard;
using Mycroft.Server.Application.Ports.Dashboard;
using Mycroft.Server.Infrastructure.Persistence;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Infrastructure.Repositories.Dashboard;

internal sealed class DashboardReadRepository(IDbConnectionFactory connectionFactory)
    : IDashboardReadRepository
{
    private const string GET_SUMMARY_SQL = """
        SELECT
            COUNT(CASE
                WHEN AssigneeId = @UserId
                    AND Status IN (@ToDo, @InProgress, @InReview)
                THEN 1
            END) AS PendingTasksCount,
            COUNT(CASE WHEN Status = @Blocked THEN 1 END) AS BlockedTasksCount
        FROM Tasks
        WHERE OrganizationId = @OrganizationId
            AND IsDeleted = 0;
        """;

    public async Task<DashboardSummaryResponse> GetSummaryAsync(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<DashboardSummaryResponse>(
            new CommandDefinition(
                GET_SUMMARY_SQL,
                new
                {
                    UserId = userId,
                    OrganizationId = organizationId,
                    ToDo = (byte)WorkspaceTaskStatus.ToDo,
                    InProgress = (byte)WorkspaceTaskStatus.InProgress,
                    InReview = (byte)WorkspaceTaskStatus.InReview,
                    Blocked = (byte)WorkspaceTaskStatus.Blocked
                },
                cancellationToken: cancellationToken));
    }
}