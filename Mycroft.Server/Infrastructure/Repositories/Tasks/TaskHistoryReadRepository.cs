using System.Data.Common;
using System.Text.Json;
using Dapper;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Domain.Entities.CrossCutting;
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
            Reason,
            Changes AS ChangesJson,
            Id
        FROM ActivityFeedEvents
        WHERE TaskId = @TaskId
            AND OrganizationId = @OrganizationId
            AND [Action] IN (N'TaskCreated', N'TaskAssigned', N'CommentCreated', N'TaskSoftDeleted', N'TaskUpdated')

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
            Changes AS ChangesJson,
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
        IEnumerable<TaskHistoryEventRow> results = await connection.QueryAsync<TaskHistoryEventRow>(
            new CommandDefinition(
                GET_TASK_HISTORY_SQL,
                new { TaskId = taskId, OrganizationId = organizationId },
                cancellationToken: cancellationToken));

        return results
            .Select(result => new TaskHistoryEventResponse(
                result.ActorUserId,
                result.ActorName,
                result.Action,
                result.TaskId,
                result.TaskTitle,
                DateTime.SpecifyKind(result.CreatedAt, DateTimeKind.Utc),
                result.PreviousStatus,
                result.NewStatus,
                result.Reason)
            {
                Changes = DeserializeChanges(result.ChangesJson)
            })
            .AsList();
    }

    private static IReadOnlyList<TaskFieldChangeResponse> DeserializeChanges(string? changesJson)
    {
        if (changesJson is null)
        {
            return Array.Empty<TaskFieldChangeResponse>();
        }

        List<TaskFieldChangeResponse> changes = JsonSerializer.Deserialize<List<TaskFieldChangeResponse>>(
            changesJson,
            new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? [];

        return changes
            .Select(change => change with
            {
                PreviousValue = ReadScalar(change.PreviousValue),
                NewValue = ReadScalar(change.NewValue)
            })
            .ToArray();
    }

    private static object? ReadScalar(object? value)
    {
        if (value is not JsonElement element)
        {
            return value;
        }

        return element.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number when element.TryGetInt32(out int number) => number,
            _ => throw new JsonException("Task field changes must contain scalar values.")
        };
    }

    private sealed record TaskHistoryEventRow(
        Guid ActorUserId,
        string ActorName,
        ActivityFeedAction Action,
        Guid TaskId,
        string TaskTitle,
        DateTime CreatedAt,
        Mycroft.Server.Domain.Entities.Workspace.TaskStatus? PreviousStatus,
        Mycroft.Server.Domain.Entities.Workspace.TaskStatus? NewStatus,
        string? Reason,
        string? ChangesJson,
        Guid Id);
}