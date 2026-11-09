namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskRestorationConflictException(string message) : Exception(message);