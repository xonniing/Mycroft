namespace Mycroft.Server.Domain.Entities.CrossCutting;

public sealed class SystemLog
{
    public Guid Id { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ExceptionDetails { get; set; }
    public string? TraceId { get; set; }
    public Guid? OrganizationId { get; set; }
    public DateTime CreatedAt { get; set; }
}