using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed class UpdateTaskRequest
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int EstimatedHours { get; init; }
    public Guid ProjectId { get; init; }
    public WorkspaceTaskStatus? Status { get; init; }
    public string? Reason { get; init; }
    public DateTime? ExpectedUpdatedAt { get; init; }
    public DateTime? DueDate { get; init; }
}