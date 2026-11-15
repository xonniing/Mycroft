using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Infrastructure.Persistence;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Infrastructure.Repositories.Workspace;

internal sealed class TaskReadRepository(IDbConnectionFactory connectionFactory)
    : ITaskReadRepository
{
    private const string DEFAULT_TITLE_SORT = "t.Title";
    private const string DEFAULT_SORT_DIRECTION = "ASC";
    private const string GET_TASK_FOR_EDIT_SQL = """
        SELECT
            t.Title,
            t.Description,
            t.EstimatedHours,
            t.ProjectId,
            t.Status,
            CASE WHEN t.Status = @BlockedStatus THEN t.BlockedReason ELSE NULL END AS Reason,
            t.DueDate,
            t.UpdatedAt,
            t.AssigneeId,
            CAST(0 AS bit) AS CanEditDueDate
        FROM Tasks AS t
        WHERE t.Id = @TaskId
            AND t.OrganizationId = @OrganizationId
            AND t.IsDeleted = 0;
        """;
    private const string GET_TASK_DUE_DATE_UPDATE_CONTEXT_SQL = """
        SELECT t.AssigneeId, t.DueDate, t.UpdatedAt
        FROM Tasks AS t
        WHERE t.Id = @TaskId
            AND t.OrganizationId = @OrganizationId
            AND t.IsDeleted = 0;
        """;

    private static readonly WorkspaceTaskStatus[] DEFAULT_ACTIVE_STATUSES =
    [
        WorkspaceTaskStatus.ToDo,
        WorkspaceTaskStatus.InProgress,
        WorkspaceTaskStatus.InReview
    ];

    /// <inheritdoc />
    public async Task<TaskListResponse> GetTasksAsync(
        TaskFilterRequest request,
        Guid organizationId,
        Guid defaultAssigneeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        List<string> filters = ["t.OrganizationId = @OrganizationId", "t.IsDeleted = 0"];
        DynamicParameters parameters = new();
        parameters.Add("OrganizationId", organizationId);

        bool hasExplicitFilters = request.Status is not null
            || request.AssigneeId.HasValue
            || request.ProjectId.HasValue;

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            Enum.TryParse(request.Status, ignoreCase: true, out WorkspaceTaskStatus status);
            filters.Add("t.Status = @Status");
            parameters.Add("Status", status);
        }

        if (request.AssigneeId.HasValue)
        {
            filters.Add("t.AssigneeId = @AssigneeId");
            parameters.Add("AssigneeId", request.AssigneeId.Value);
        }

        if (request.ProjectId.HasValue)
        {
            filters.Add("t.ProjectId = @ProjectId");
            parameters.Add("ProjectId", request.ProjectId.Value);
        }

        if (!hasExplicitFilters)
        {
            filters.Add("t.AssigneeId = @DefaultAssigneeId");
            filters.Add("t.Status IN @DefaultActiveStatuses");
            parameters.Add("DefaultAssigneeId", defaultAssigneeId);
            parameters.Add("DefaultActiveStatuses", DEFAULT_ACTIVE_STATUSES);
        }

        int pageSize = Math.Clamp(request.PageSize, 1, 50);
        long offset = ((long)Math.Max(request.Page, 1) - 1) * pageSize;
        parameters.Add("Offset", offset);
        parameters.Add("PageSize", pageSize);

        string filterSql = string.Join(" AND ", filters);
        string sortColumn = GetSortColumn(request.SortBy);
        string sortDirection = GetSortDirection(request.SortDirection);
        string sql = $"""
            SELECT COUNT(1)
            FROM Tasks AS t
            WHERE {filterSql};

            SELECT t.Id, t.Title, t.Status, t.EstimatedHours, t.DueDate, t.CreatedAt
            FROM Tasks AS t
            WHERE {filterSql}
            ORDER BY {sortColumn} {sortDirection}, t.Id ASC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        await using DbConnection connection = connectionFactory.CreateConnection();
        using SqlMapper.GridReader result = await connection.QueryMultipleAsync(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));

        int totalCount = await result.ReadSingleAsync<int>();
        List<TaskListItemResponse> items = (await result.ReadAsync<TaskListItemResponse>()).AsList();

        return new TaskListResponse(items, request.Page, pageSize, totalCount);
    }

    /// <inheritdoc />
    public async Task<TaskForEditResponse?> GetTaskForEditAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<TaskForEditResponse>(
            new CommandDefinition(
                GET_TASK_FOR_EDIT_SQL,
                new
                {
                    TaskId = taskId,
                    OrganizationId = organizationId,
                    BlockedStatus = WorkspaceTaskStatus.Blocked
                },
                cancellationToken: cancellationToken));
    }

    /// <inheritdoc />
    public async Task<TaskDueDateUpdateContext?> GetTaskDueDateUpdateContextAsync(
        Guid taskId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<TaskDueDateUpdateContext>(
            new CommandDefinition(
                GET_TASK_DUE_DATE_UPDATE_CONTEXT_SQL,
                new { TaskId = taskId, OrganizationId = organizationId },
                cancellationToken: cancellationToken));
    }

    private static string GetSortColumn(string sortBy)
    {
        return sortBy.ToLowerInvariant() switch
        {
            TaskFilterRequest.STATUS_SORT => "t.Status",
            TaskFilterRequest.ESTIMATED_HOURS_SORT => "t.EstimatedHours",
            TaskFilterRequest.DUE_DATE_SORT => "t.DueDate",
            TaskFilterRequest.TITLE_SORT => DEFAULT_TITLE_SORT,
            _ => DEFAULT_TITLE_SORT
        };
    }

    private static string GetSortDirection(string sortDirection)
    {
        return sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase)
            ? "DESC"
            : DEFAULT_SORT_DIRECTION;
    }
}