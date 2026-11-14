using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed record TaskListResponse(
    IReadOnlyList<TaskListItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);

public sealed record TaskListItemResponse(
    Guid Id,
    string Title,
    WorkspaceTaskStatus Status,
    int EstimatedHours,
    DateTime? DueDate,
    DateTime CreatedAt);