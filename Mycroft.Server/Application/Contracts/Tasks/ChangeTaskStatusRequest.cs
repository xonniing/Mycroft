using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed class ChangeTaskStatusRequest
{
    public WorkspaceTaskStatus NewStatus { get; init; }
    public string? Comment { get; init; }
}