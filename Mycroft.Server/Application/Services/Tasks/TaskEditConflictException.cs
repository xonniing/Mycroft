namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskEditConflictException()
    : Exception("The task has changed since it was loaded. Reload it before trying again.");