using System.Data;
using System.Data.Common;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Persistence;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.Workspace;

internal sealed class TaskTrashRepository(
    MycroftDbContext dbContext,
    IActivityFeedRepository activityFeedRepository,
    IDbConnectionFactory connectionFactory,
    ILogger<TaskTrashRepository> logger) : ITaskTrashRepository
{
    private const string PURGE_LOCK_RESOURCE = "Mycroft.TaskTrash.Purge";
    private const string ACQUIRE_PURGE_LOCK_SQL = """
        DECLARE @lockResult int;
        EXEC @lockResult = sys.sp_getapplock
            @Resource = @resource,
            @LockMode = N'Exclusive',
            @LockOwner = N'Session',
            @LockTimeout = 0;
        SELECT @lockResult;
        """;
    private const string RELEASE_PURGE_LOCK_SQL = """
        EXEC sys.sp_releaseapplock
            @Resource = @resource,
            @LockOwner = N'Session';
        """;
    private const string GET_EXPIRED_TASKS_SQL = """
        SELECT Id
        FROM Tasks
        WHERE IsDeleted = 1
            AND DeletedAt < DATEADD(day, -30, SYSUTCDATETIME())
        ORDER BY DeletedAt, Id;
        """;
    private const string GET_ELIGIBLE_TASK_ORGANIZATION_SQL = """
        SELECT OrganizationId
        FROM Tasks WITH (UPDLOCK, ROWLOCK)
        WHERE Id = @taskId
            AND IsDeleted = 1
            AND DeletedAt < DATEADD(day, -30, SYSUTCDATETIME());
        """;
    private const string PURGE_TASK_SQL = """
        DELETE FROM Attachments
        WHERE TaskId = @taskId AND OrganizationId = @organizationId;

        DELETE attachment
        FROM Attachments AS attachment
        INNER JOIN Comments AS comment
            ON comment.Id = attachment.CommentId
            AND comment.OrganizationId = attachment.OrganizationId
        WHERE comment.TaskId = @taskId
            AND comment.OrganizationId = @organizationId;

        DELETE FROM Comments
        WHERE TaskId = @taskId AND OrganizationId = @organizationId;

        DELETE FROM TimeEntries
        WHERE TaskId = @taskId AND OrganizationId = @organizationId;

        DELETE FROM Tasks
        WHERE Id = @taskId
            AND OrganizationId = @organizationId
            AND IsDeleted = 1
            AND DeletedAt < DATEADD(day, -30, SYSUTCDATETIME());
        """;

    private static readonly JsonSerializerOptions TASK_SNAPSHOT_JSON_OPTIONS =
        new(JsonSerializerDefaults.Web);

    /// <inheritdoc />
    public async Task<WorkspaceTask?> GetByIdAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Tasks.SingleOrDefaultAsync(
            task => task.Id == taskId && task.OrganizationId == organizationId,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(
        WorkspaceTask task,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);

        if (task.IsDeleted)
        {
            string actorFullName = await GetActorFullNameAsync(
                actorId,
                task.OrganizationId,
                cancellationToken);
            DateTime createdAt = DateTime.UtcNow;
            List<string> attachmentNames = await dbContext.Attachments
                .AsNoTracking()
                .Where(attachment => attachment.TaskId == task.Id
                    && attachment.OrganizationId == task.OrganizationId)
                .OrderBy(attachment => attachment.OriginalName)
                .Select(attachment => attachment.OriginalName)
                .ToListAsync(cancellationToken);
            string taskSnapshot = JsonSerializer.Serialize(
                new TaskSnapshot(1, task.Title, task.Description, attachmentNames),
                TASK_SNAPSHOT_JSON_OPTIONS);
            UserActionLog actionLog = new()
            {
                Id = Guid.NewGuid(),
                UserId = actorId,
                TaskId = task.Id,
                OrganizationId = task.OrganizationId,
                ActionType = "SOFT_DELETE",
                TaskSnapshot = taskSnapshot,
                CreatedAt = createdAt
            };
            dbContext.UserActionLogs.Add(actionLog);

            ActivityFeedEvent activityFeedEvent = ActivityFeedEvent.Create(
                Guid.NewGuid(),
                actorId,
                actorFullName,
                ActivityFeedAction.TaskSoftDeleted,
                task.Id,
                task.Title,
                task.OrganizationId,
                createdAt);
            activityFeedRepository.Append(activityFeedEvent);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task PurgeExpiredTasksAsync(CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        bool lockAcquired = false;
        try
        {
            lockAcquired = await TryAcquirePurgeLockAsync(connection, cancellationToken);
            if (!lockAcquired)
            {
                return;
            }

            List<Guid> expiredTaskIds = await GetExpiredTaskIdsAsync(connection, cancellationToken);
            foreach (Guid taskId in expiredTaskIds)
            {
                try
                {
                    await PurgeTaskAsync(connection, taskId, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    logger.LogError(
                        exception,
                        "Failed to purge expired task {TaskId}; it will be retried in the next scheduled batch.",
                        taskId);
                }
            }
        }
        finally
        {
            if (lockAcquired && connection.State == ConnectionState.Open)
            {
                await ReleasePurgeLockAsync(connection);
            }
        }
    }

    private static async Task<bool> TryAcquirePurgeLockAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = ACQUIRE_PURGE_LOCK_SQL;
        AddParameter(command, "@resource", PURGE_LOCK_RESOURCE);

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        return result is not null && Convert.ToInt32(result) >= 0;
    }

    private static async Task ReleasePurgeLockAsync(DbConnection connection)
    {
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = RELEASE_PURGE_LOCK_SQL;
        AddParameter(command, "@resource", PURGE_LOCK_RESOURCE);
        await command.ExecuteNonQueryAsync(CancellationToken.None);
    }

    private static async Task<List<Guid>> GetExpiredTaskIdsAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = GET_EXPIRED_TASKS_SQL;
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        List<Guid> taskIds = [];
        while (await reader.ReadAsync(cancellationToken))
        {
            taskIds.Add(reader.GetGuid(0));
        }

        return taskIds;
    }

    private static async Task PurgeTaskAsync(
        DbConnection connection,
        Guid taskId,
        CancellationToken cancellationToken)
    {
        await using DbTransaction transaction = await connection.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken);

        await using DbCommand eligibilityCommand = connection.CreateCommand();
        eligibilityCommand.Transaction = transaction;
        eligibilityCommand.CommandText = GET_ELIGIBLE_TASK_ORGANIZATION_SQL;
        AddParameter(eligibilityCommand, "@taskId", taskId);

        object? organizationResult = await eligibilityCommand.ExecuteScalarAsync(cancellationToken);
        if (organizationResult is not Guid organizationId)
        {
            await transaction.CommitAsync(cancellationToken);
            return;
        }

        await using DbCommand purgeCommand = connection.CreateCommand();
        purgeCommand.Transaction = transaction;
        purgeCommand.CommandText = PURGE_TASK_SQL;
        AddParameter(purgeCommand, "@taskId", taskId);
        AddParameter(purgeCommand, "@organizationId", organizationId);
        await purgeCommand.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static void AddParameter(DbCommand command, string name, object value)
    {
        DbParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }

    private async Task<string> GetActorFullNameAsync(
        Guid actorId,
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .AsNoTracking()
            .Where(user => user.Id == actorId
                && user.OrganizationId == organizationId
                && !user.IsDeleted)
            .Select(user => user.FullName)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("The task actor is unavailable in this organization.");
    }

    private sealed record TaskSnapshot(
        int SchemaVersion,
        string Title,
        string? Description,
        IReadOnlyList<string> AttachmentNames);
}