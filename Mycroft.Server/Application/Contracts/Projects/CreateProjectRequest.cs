namespace Mycroft.Server.Application.Contracts.Projects;

public sealed class CreateProjectRequest
{
    public string Name { get; init; } = string.Empty;
}