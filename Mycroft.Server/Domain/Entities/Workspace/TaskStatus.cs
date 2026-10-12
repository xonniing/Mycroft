namespace Mycroft.Server.Domain.Entities.Workspace;

public enum TaskStatus : byte
{
    ToDo = 1,
    InProgress = 2,
    InReview = 3,
    Done = 4,
    Blocked = 5
}