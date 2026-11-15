using System.Text.Json.Serialization;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Contracts.Calendar;

public sealed record CalendarTaskResponse(
    Guid Id,
    string Title,
    WorkspaceTaskStatus Status,
    DateTime DueDate,
    DateTime? UpdatedAt,
    [property: JsonIgnore] Guid? AssigneeId,
    bool CanReschedule);