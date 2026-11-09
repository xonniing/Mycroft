using Mycroft.Server.Domain.Entities.CrossCutting;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed record TaskHistoryEventResponse(
    Guid ActorUserId,
    string ActorName,
    ActivityFeedAction Action,
    Guid TaskId,
    string TaskTitle,
    DateTime CreatedAt,
    WorkspaceTaskStatus? PreviousStatus,
    WorkspaceTaskStatus? NewStatus,
    string? Reason);