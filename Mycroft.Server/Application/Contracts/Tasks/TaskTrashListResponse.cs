namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed record TaskTrashListResponse(IReadOnlyList<TrashTaskResponse> Items);