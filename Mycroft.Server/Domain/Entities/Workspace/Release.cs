namespace Mycroft.Server.Domain.Entities.Workspace;

public sealed class Release
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid ProjectId { get; set; }
    public Guid OrganizationId { get; set; }
}