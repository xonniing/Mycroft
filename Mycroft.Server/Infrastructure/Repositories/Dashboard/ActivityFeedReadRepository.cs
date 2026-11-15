using System.Data.Common;
using System.Text.Json;
using Dapper;
using Mycroft.Server.Application.Contracts.Dashboard;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Dashboard;
using Mycroft.Server.Domain.Entities.CrossCutting;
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
            NewStatus,
            Changes AS ChangesJson
        FROM ActivityFeedEvents
        WHERE OrganizationId = @OrganizationId
        ORDER BY CreatedAt DESC, Id DESC;
        """;

    public async Task<IReadOnlyList<ActivityItemResponse>> GetRecentActivityAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<ActivityItemRow> activity = await connection.QueryAsync<ActivityItemRow>(
            new CommandDefinition(
                GET_RECENT_ACTIVITY_SQL,
                new { OrganizationId = organizationId },
                cancellationToken: cancellationToken));

        return activity
            .Select(item => new ActivityItemResponse(
                item.ActorUserId,
                item.ActorName,
                item.Action,
                item.TaskId,
                item.TaskTitle,
                item.CreatedAt,
                item.PreviousStatus,
                item.NewStatus)
            {
                Changes = DeserializeChanges(item.ChangesJson)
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

    private sealed record ActivityItemRow(
        Guid ActorUserId,
        string ActorName,
        ActivityFeedAction Action,
        Guid TaskId,
        string TaskTitle,
        DateTime CreatedAt,
        Mycroft.Server.Domain.Entities.Workspace.TaskStatus? PreviousStatus,
        Mycroft.Server.Domain.Entities.Workspace.TaskStatus? NewStatus,
        string? ChangesJson);
}