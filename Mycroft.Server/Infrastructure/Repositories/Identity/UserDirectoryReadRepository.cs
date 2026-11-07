using System.Data.Common;
using Dapper;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Infrastructure.Persistence;

namespace Mycroft.Server.Infrastructure.Repositories.Identity;

internal sealed class UserDirectoryReadRepository(IDbConnectionFactory connectionFactory)
    : IUserDirectoryReadRepository
{
    internal const int MAX_PAGE_SIZE = 20;

    internal const string SEARCH_USERS_SQL = """
        SELECT COUNT(1)
        FROM Users
        WHERE OrganizationId = @OrganizationId
            AND IsDeleted = 0
            AND FullName COLLATE Latin1_General_100_CI_AS LIKE @Search ESCAPE '\';

        SELECT Id, FullName
        FROM Users
        WHERE OrganizationId = @OrganizationId
            AND IsDeleted = 0
            AND FullName COLLATE Latin1_General_100_CI_AS LIKE @Search ESCAPE '\'
        ORDER BY FullName COLLATE Latin1_General_100_CI_AS ASC, Id ASC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        """;

    internal const string GET_USER_BY_ID_SQL = """
        SELECT Id, FullName
        FROM Users
        WHERE Id = @UserId
            AND OrganizationId = @OrganizationId
            AND IsDeleted = 0;
        """;

    public async Task<(IReadOnlyList<UserDirectoryItemResponse> Items, int TotalCount)> SearchAsync(
        string search,
        int page,
        int pageSize,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        using SqlMapper.GridReader result = await connection.QueryMultipleAsync(
            BuildSearchCommand(search, page, pageSize, organizationId, cancellationToken));

        int totalCount = await result.ReadSingleAsync<int>();
        List<UserDirectoryItemResponse> items =
            (await result.ReadAsync<UserDirectoryItemResponse>()).AsList();
        return (items, totalCount);
    }

    public async Task<UserDirectoryItemResponse?> GetByIdAsync(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<UserDirectoryItemResponse>(
            BuildGetByIdCommand(userId, organizationId, cancellationToken));
    }

    internal static CommandDefinition BuildSearchCommand(
        string search,
        int page,
        int pageSize,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(search);

        int safePage = Math.Max(page, 1);
        int safePageSize = Math.Clamp(pageSize, 1, MAX_PAGE_SIZE);
        long offset = ((long)safePage - 1) * safePageSize;
        DynamicParameters parameters = new();
        parameters.Add("OrganizationId", organizationId);
        parameters.Add("Search", $"%{EscapeLikePattern(search.Trim())}%");
        parameters.Add("Offset", offset);
        parameters.Add("PageSize", safePageSize);

        return new CommandDefinition(
            SEARCH_USERS_SQL,
            parameters,
            cancellationToken: cancellationToken);
    }

    internal static CommandDefinition BuildGetByIdCommand(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        DynamicParameters parameters = new();
        parameters.Add("UserId", userId);
        parameters.Add("OrganizationId", organizationId);

        return new CommandDefinition(
            GET_USER_BY_ID_SQL,
            parameters,
            cancellationToken: cancellationToken);
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal)
            .Replace("[", "\\[", StringComparison.Ordinal);
    }
}