using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Infrastructure.Persistence;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Infrastructure.Repositories.CoreTracking;

internal sealed class TrackingTaskReadRepository(IDbConnectionFactory connectionFactory)
    : ITrackingTaskReadRepository
{
    private const string GET_ELIGIBLE_TASKS_SQL = """
        SELECT
            t.Id,
            t.Title,
            CASE t.Status
                WHEN @ToDoStatus THEN N'ToDo'
                WHEN @InProgressStatus THEN N'InProgress'
                WHEN @InReviewStatus THEN N'InReview'
                WHEN @BlockedStatus THEN N'Blocked'
            END AS Status
        FROM Tasks AS t
        WHERE t.OrganizationId = @OrganizationId
            AND t.IsDeleted = 0
            AND t.Status IN @EligibleStatuses
        ORDER BY t.Title ASC, t.Id ASC;
        """;
    private const string GET_ELIGIBLE_TASK_SQL = """
        SELECT
            t.Id,
            t.Title,
            CASE t.Status
                WHEN @ToDoStatus THEN N'ToDo'
                WHEN @InProgressStatus THEN N'InProgress'
                WHEN @InReviewStatus THEN N'InReview'
                WHEN @BlockedStatus THEN N'Blocked'
            END AS Status
        FROM Tasks AS t
        WHERE t.Id = @TaskId
            AND t.OrganizationId = @OrganizationId
            AND t.IsDeleted = 0
            AND t.Status IN @EligibleStatuses;
        """;

    private static readonly WorkspaceTaskStatus[] ELIGIBLE_STATUSES =
    [
        WorkspaceTaskStatus.ToDo,
        WorkspaceTaskStatus.InProgress,
        WorkspaceTaskStatus.InReview,
        WorkspaceTaskStatus.Blocked
    ];

    /// <inheritdoc />
    public async Task<TrackingTaskDto?> GetEligibleTaskAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<TrackingTaskDto>(
            new CommandDefinition(
                GET_ELIGIBLE_TASK_SQL,
                GetTaskParameters(taskId, organizationId),
                cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TrackingTaskDto>> GetEligibleTasksAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<TrackingTaskDto> tasks = await connection.QueryAsync<TrackingTaskDto>(
            new CommandDefinition(
                GET_ELIGIBLE_TASKS_SQL,
                GetTaskParameters(null, organizationId),
                cancellationToken: cancellationToken));

        return tasks.AsList();
    }

    private static object GetTaskParameters(Guid? taskId, Guid organizationId)
    {
        return new
        {
            TaskId = taskId,
            OrganizationId = organizationId,
            EligibleStatuses = ELIGIBLE_STATUSES,
            ToDoStatus = WorkspaceTaskStatus.ToDo,
            InProgressStatus = WorkspaceTaskStatus.InProgress,
            InReviewStatus = WorkspaceTaskStatus.InReview,
            BlockedStatus = WorkspaceTaskStatus.Blocked
        };
    }
}