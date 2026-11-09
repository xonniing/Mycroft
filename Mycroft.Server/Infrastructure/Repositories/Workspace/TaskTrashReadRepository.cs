using System.Data;
using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Workspace;

internal sealed class TaskTrashReadRepository(IDbConnectionFactory connectionFactory)
    : ITaskTrashReadRepository
{
    private const string GET_RESTORABLE_TASKS_SQL = """
        SELECT t.Id, t.Title, t.DeletedAt
        FROM Tasks AS t
        WHERE t.OrganizationId = @OrganizationId
            AND t.IsDeleted = 1
            AND t.DeletedAt >= @MinimumDeletedAt;
        """;

    /// <inheritdoc />
    public async Task<IReadOnlyList<TrashTaskResponse>> GetRestorableTasksAsync(
        Guid organizationId,
        DateTime currentUtcTime,
        CancellationToken cancellationToken = default)
    {
        CommandDefinition command = BuildGetRestorableTasksCommand(
            organizationId,
            currentUtcTime,
            cancellationToken);
        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<TrashTaskResponse> tasks = await connection.QueryAsync<TrashTaskResponse>(command);

        return tasks.Select(NormalizeDeletedAtToUtc).ToList();
    }

    internal static CommandDefinition BuildGetRestorableTasksCommand(
        Guid organizationId,
        DateTime currentUtcTime,
        CancellationToken cancellationToken = default)
    {
        DynamicParameters parameters = new();
        parameters.Add("OrganizationId", organizationId, DbType.Guid);
        parameters.Add("MinimumDeletedAt", currentUtcTime.AddDays(-30), DbType.DateTime2);

        return new CommandDefinition(
            GET_RESTORABLE_TASKS_SQL,
            parameters,
            cancellationToken: cancellationToken);
    }

    internal static TrashTaskResponse NormalizeDeletedAtToUtc(TrashTaskResponse task)
    {
        return task with
        {
            DeletedAt = DateTime.SpecifyKind(task.DeletedAt, DateTimeKind.Utc)
        };
    }
}