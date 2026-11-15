using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Calendar;
using Mycroft.Server.Application.Ports.Calendar;
using Mycroft.Server.Infrastructure.Persistence;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Infrastructure.Repositories.Workspace;

internal sealed class CalendarTaskReadRepository(IDbConnectionFactory connectionFactory)
    : ICalendarTaskReadRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CalendarTaskResponse>> GetTasksAsync(
        CalendarTasksRequest request,
        Guid organizationId,
        Guid defaultAssigneeId,
        CancellationToken cancellationToken = default)
    {
        List<string> filters =
        [
            "t.OrganizationId = @OrganizationId",
            "t.IsDeleted = 0",
            "t.DueDate >= @StartDate",
            "t.DueDate < @EndDateExclusive"
        ];
        DynamicParameters parameters = new();
        parameters.Add("OrganizationId", organizationId);
        parameters.Add("StartDate", request.StartDate.Date);
        parameters.Add("EndDateExclusive", request.EndDate.Date.AddDays(1));

        bool hasExplicitFilters = !string.IsNullOrWhiteSpace(request.Status)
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
            parameters.Add("DefaultAssigneeId", defaultAssigneeId);
        }

        string filterSql = string.Join(" AND ", filters);
        string sql = $"""
            SELECT t.Id, t.Title, t.Status, t.DueDate, t.UpdatedAt, t.AssigneeId,
                CAST(0 AS bit) AS CanReschedule
            FROM Tasks AS t
            WHERE {filterSql}
            ORDER BY t.DueDate ASC, t.Title ASC, t.Id ASC;
            """;

        await using DbConnection connection = connectionFactory.CreateConnection();
        IEnumerable<CalendarTaskResponse> tasks = await connection.QueryAsync<CalendarTaskResponse>(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));

        return tasks.AsList();
    }
}