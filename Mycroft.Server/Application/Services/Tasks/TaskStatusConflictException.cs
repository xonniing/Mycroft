namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskStatusConflictException()
    : Exception("The task cannot transition to the requested status.");