namespace Mycroft.Server.Domain.Entities.Workspace;

public sealed class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BudgetHours { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? ClientId { get; set; }
    public bool IsArchived { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
}