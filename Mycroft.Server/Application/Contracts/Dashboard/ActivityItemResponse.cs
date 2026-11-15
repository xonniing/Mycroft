using Mycroft.Server.Domain.Entities.CrossCutting;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Contracts.Dashboard;

public sealed record ActivityItemResponse(
    Guid ActorUserId,
    string ActorName,
    ActivityFeedAction Action,
    Guid TaskId,
    string TaskTitle,
    DateTime CreatedAt,
    WorkspaceTaskStatus? PreviousStatus,
    WorkspaceTaskStatus? NewStatus)
{
    public IReadOnlyList<Mycroft.Server.Application.Contracts.Tasks.TaskFieldChangeResponse> Changes { get; init; }
        = Array.Empty<Mycroft.Server.Application.Contracts.Tasks.TaskFieldChangeResponse>();
}