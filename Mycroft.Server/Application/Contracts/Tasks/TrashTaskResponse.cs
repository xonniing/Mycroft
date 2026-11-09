namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed record TrashTaskResponse(Guid Id, string Title, DateTime DeletedAt);