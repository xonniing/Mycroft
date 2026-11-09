using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Tasks;

internal sealed class TaskHistoryReadRepository(IDbConnectionFactory connectionFactory)
    : ITaskHistoryReadRepository
{
    private const string GET_TASK_HISTORY_SQL = """
        SELECT
            ActorUserId,
            ActorName,
            [Action],
            TaskId,
            TaskTitleSnapshot AS TaskTitle,
            CreatedAt,
            PreviousStatus,
            NewStatus,
            CAST(NULL AS NVARCHAR(255)) AS Reason,
            Id
        FROM ActivityFeedEvents
        WHERE TaskId = @TaskId
            AND OrganizationId = @OrganizationId
            AND [Action] IN (N'TaskCreated', N'TaskAssigned', N'CommentCreated', N'TaskSoftDeleted')

        UNION ALL

        SELECT
            ActorUserId,
            ActorName,
            CAST(N'TaskStatusChanged' AS NVARCHAR(50)) AS [Action],
            TaskId,
            TaskTitleSnapshot AS TaskTitle,
            CreatedAt,
            CASE PreviousStatus
                WHEN 1 THEN N'ToDo'
                WHEN 2 THEN N'InProgress'
                WHEN 3 THEN N'InReview'
                WHEN 4 THEN N'Done'
                WHEN 5 THEN N'Blocked'
            END AS PreviousStatus,
            CASE NewStatus
                WHEN 1 THEN N'ToDo'
                WHEN 2 THEN N'InProgress'
                WHEN 3 THEN N'InReview'
                WHEN 4 THEN N'Done'
                WHEN 5 THEN N'Blocked'
            END AS NewStatus,
            CASE WHEN NewStatus = 5 THEN Reason ELSE NULL END AS Reason,
            Id
        FROM TaskStatusTransitions
        WHERE TaskId = @TaskId
            AND OrganizationId = @OrganizationId

        ORDER BY CreatedAt DESC, Id DESC;
        """;

    /// <inheritdoc />
    public async Task<IReadOnlyList<TaskHistoryEventResponse>> GetTaskHistoryAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<TaskHistoryEventResponse> results = await connection.QueryAsync<TaskHistoryEventResponse>(
            new CommandDefinition(
                GET_TASK_HISTORY_SQL,
                new { TaskId = taskId, OrganizationId = organizationId },
                cancellationToken: cancellationToken));

        return results
            .Select(result => result with
            {
                CreatedAt = DateTime.SpecifyKind(result.CreatedAt, DateTimeKind.Utc)
            })
            .AsList();
    }
}