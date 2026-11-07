namespace Mycroft.Server.Application.Contracts.Identity;

public sealed record UserDirectorySearchResponse(
    IReadOnlyList<UserDirectoryItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);