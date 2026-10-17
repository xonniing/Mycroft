using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Services.Identity;

internal sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private const string USER_ID_CLAIM = "UserId";
    private const string ORGANIZATION_ID_CLAIM = "OrganizationId";
    private const string ROLE_CLAIM = "Role";
    private const string ACCOUNT_TYPE_CLAIM = "AccountType";

    public Guid UserId => GetRequiredGuidClaim(USER_ID_CLAIM);

    public Guid OrganizationId => GetRequiredGuidClaim(ORGANIZATION_ID_CLAIM);

    public UserRole Role => GetRequiredEnumClaim<UserRole>(ROLE_CLAIM);

    public AccountType AccountType => GetRequiredEnumClaim<AccountType>(ACCOUNT_TYPE_CLAIM);

    private Guid GetRequiredGuidClaim(string claimType)
    {
        string claimValue = GetRequiredClaim(claimType);
        if (!Guid.TryParse(claimValue, out Guid identifier) || identifier == Guid.Empty)
        {
            throw InvalidClaim(claimType);
        }

        return identifier;
    }

    private TEnum GetRequiredEnumClaim<TEnum>(string claimType)
        where TEnum : struct, Enum
    {
        string claimValue = GetRequiredClaim(claimType);
        if (!byte.TryParse(claimValue, NumberStyles.None, CultureInfo.InvariantCulture, out byte numericValue))
        {
            throw InvalidClaim(claimType);
        }

        TEnum enumValue = (TEnum)Enum.ToObject(typeof(TEnum), numericValue);
        if (!Enum.IsDefined(enumValue))
        {
            throw InvalidClaim(claimType);
        }

        return enumValue;
    }

    private string GetRequiredClaim(string claimType)
    {
        ClaimsPrincipal? principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException("The current request is not authenticated.");
        }

        return principal.FindFirst(claimType)?.Value ?? throw InvalidClaim(claimType);
    }

    private static UnauthorizedAccessException InvalidClaim(string claimType)
    {
        return new UnauthorizedAccessException($"The authenticated principal has an invalid '{claimType}' claim.");
    }
}