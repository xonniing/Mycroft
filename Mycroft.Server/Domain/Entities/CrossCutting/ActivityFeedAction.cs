namespace Mycroft.Server.Domain.Entities.CrossCutting;

public enum ActivityFeedAction
{
    TaskCreated,
    TaskAssigned,
    TaskStatusChanged,
    TaskUpdated,
    CommentCreated,
    TaskSoftDeleted
}