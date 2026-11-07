namespace Mycroft.Server.Application.Contracts.Identity;

public sealed record UserDirectorySearchRequest(string? Search, int Page = 1);