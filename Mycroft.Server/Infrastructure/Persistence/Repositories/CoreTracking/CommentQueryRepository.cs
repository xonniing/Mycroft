using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.CoreTracking;

internal sealed class CommentQueryRepository(IDbConnectionFactory connectionFactory)
    : ICommentQueryRepository
{
    private const string GET_BY_TASK_ID_SQL = """
        SELECT
            comment.Id,
            comment.TaskId,
            comment.UserId,
            comment.Content,
            [user].FullName,
            comment.CreatedAt
        FROM Comments AS comment
        INNER JOIN Users AS [user]
            ON [user].Id = comment.UserId
            AND [user].OrganizationId = comment.OrganizationId
        WHERE comment.TaskId = @TaskId
            AND comment.OrganizationId = @OrganizationId
        ORDER BY comment.CreatedAt ASC, comment.Id ASC;
        """;

    private const string GET_ACTIVITY_SNAPSHOT_SQL = """
        SELECT
            [user].FullName AS ActorFullName,
            task.Title AS TaskTitle
        FROM Tasks AS task
        INNER JOIN Users AS [user]
            ON [user].Id = @ActorUserId
            AND [user].OrganizationId = task.OrganizationId
        WHERE task.Id = @TaskId
            AND task.OrganizationId = @OrganizationId;
        """;

    private const string GET_BY_ID_SQL = """
        SELECT
            comment.Id,
            comment.TaskId,
            comment.UserId,
            comment.Content,
            [user].FullName,
            comment.CreatedAt
        FROM Comments AS comment
        INNER JOIN Users AS [user]
            ON [user].Id = comment.UserId
            AND [user].OrganizationId = comment.OrganizationId
        WHERE comment.Id = @CommentId
            AND comment.OrganizationId = @OrganizationId;
        """;

    public async Task<IReadOnlyList<CommentDto>> GetByTaskIdAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<CommentDto> comments = await connection.QueryAsync<CommentDto>(
            new CommandDefinition(
                GET_BY_TASK_ID_SQL,
                new { TaskId = taskId, OrganizationId = organizationId },
                cancellationToken: cancellationToken));

        return comments.AsList();
    }

    public async Task<CommentActivitySnapshotDto?> GetActivitySnapshotAsync(
        Guid taskId,
        Guid actorUserId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<CommentActivitySnapshotDto>(
            new CommandDefinition(
                GET_ACTIVITY_SNAPSHOT_SQL,
                new
                {
                    TaskId = taskId,
                    ActorUserId = actorUserId,
                    OrganizationId = organizationId
                },
                cancellationToken: cancellationToken));
    }

    public async Task<CommentDto?> GetByIdAsync(
        Guid commentId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<CommentDto>(
            new CommandDefinition(
                GET_BY_ID_SQL,
                new { CommentId = commentId, OrganizationId = organizationId },
                cancellationToken: cancellationToken));
    }
}