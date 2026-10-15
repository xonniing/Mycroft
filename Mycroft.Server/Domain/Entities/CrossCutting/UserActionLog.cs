namespace Mycroft.Server.Domain.Entities.CrossCutting;

public sealed class UserActionLog
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public Guid TaskId { get; set; }
    public Guid OrganizationId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string TaskSnapshot { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}