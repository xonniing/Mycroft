namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskDueDateForbiddenException()
    : Exception("Only the task assignee or a manager can change its due date.");