using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Services.Identity;

public interface IUserDirectoryService
{
    Task<UserDirectorySearchResponse> SearchAsync(
        UserDirectorySearchRequest request,
        CancellationToken cancellationToken = default);

    Task<UserDirectoryItemResponse?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}