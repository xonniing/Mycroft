namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed class CreateTaskRequest
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int EstimatedHours { get; init; }
    public Guid ProjectId { get; init; }
}