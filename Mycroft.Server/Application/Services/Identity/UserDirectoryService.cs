using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;

namespace Mycroft.Server.Application.Services.Identity;

public sealed class UserDirectoryService(
    IUserDirectoryReadRepository userDirectoryReadRepository,
    ICurrentUser currentUser) : IUserDirectoryService
{
    private const int PAGE_SIZE = 20;

    public async Task<UserDirectorySearchResponse> SearchAsync(
        UserDirectorySearchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        int page = Math.Max(request.Page, 1);
        string search = request.Search?.Trim() ?? string.Empty;
        if (search.Length == 0)
        {
            return new UserDirectorySearchResponse([], page, PAGE_SIZE, 0);
        }

        (IReadOnlyList<UserDirectoryItemResponse> items, int totalCount) =
            await userDirectoryReadRepository.SearchAsync(
                search,
                page,
                PAGE_SIZE,
                currentUser.OrganizationId,
                cancellationToken);

        return new UserDirectorySearchResponse(items, page, PAGE_SIZE, totalCount);
    }

    public Task<UserDirectoryItemResponse?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return userDirectoryReadRepository.GetByIdAsync(
            userId,
            currentUser.OrganizationId,
            cancellationToken);
    }
}