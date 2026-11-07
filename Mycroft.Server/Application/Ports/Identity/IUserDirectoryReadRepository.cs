using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Ports.Identity;

public interface IUserDirectoryReadRepository
{
    Task<(IReadOnlyList<UserDirectoryItemResponse> Items, int TotalCount)> SearchAsync(
        string search,
        int page,
        int pageSize,
        Guid organizationId,
        CancellationToken cancellationToken = default);

    Task<UserDirectoryItemResponse?> GetByIdAsync(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}