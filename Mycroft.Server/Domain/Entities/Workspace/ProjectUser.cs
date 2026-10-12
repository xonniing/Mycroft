namespace Mycroft.Server.Domain.Entities.Workspace;

public sealed class ProjectUser
{
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
}