using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Application.Contracts.Calendar;

public sealed record CalendarTaskResponse(
    Guid Id,
    string Title,
    WorkspaceTaskStatus Status,
    DateTime DueDate);