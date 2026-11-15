using System.Text.Json.Serialization;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed record TaskForEditResponse(
    string Title,
    string? Description,
    int EstimatedHours,
    Guid ProjectId,
    WorkspaceTaskStatus Status,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Reason,
    DateTime? DueDate,
    DateTime? UpdatedAt,
    [property: JsonIgnore] Guid? AssigneeId,
    bool CanEditDueDate);