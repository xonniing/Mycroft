using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Infrastructure.Security;

internal sealed class JwtTokenService : IJwtTokenService, IDisposable
{
    private const string USER_ID_CLAIM = "UserId";
    private const string ORGANIZATION_ID_CLAIM = "OrganizationId";
    private const string ROLE_CLAIM = "Role";
    private const string ACCOUNT_TYPE_CLAIM = "AccountType";

    private readonly JwtOptions _options;
    private readonly RSA _privateKey;
    private readonly SigningCredentials _signingCredentials;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
        _options.Validate();
        _privateKey = _options.CreateActivePrivateKey();
        RsaSecurityKey signingKey = new(_privateKey) { KeyId = _options.ActiveKeyId };
        _signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.RsaSha256);
    }

    public string CreateAccessToken(
        Guid userId,
        Guid organizationId,
        UserRole role,
        AccountType accountType)
    {
        if (userId == Guid.Empty || organizationId == Guid.Empty)
        {
            throw new ArgumentException("JWT user and organization identifiers cannot be empty.");
        }

        if (!Enum.IsDefined(role) || !Enum.IsDefined(accountType))
        {
            throw new ArgumentOutOfRangeException(nameof(role), "JWT role and account type must be defined enum values.");
        }

        DateTime issuedAtUtc = DateTime.UtcNow;
        List<Claim> claims =
        [
            new Claim(USER_ID_CLAIM, userId.ToString()),
            new Claim(ORGANIZATION_ID_CLAIM, organizationId.ToString()),
            new Claim(ROLE_CLAIM, ((byte)role).ToString(CultureInfo.InvariantCulture)),
            new Claim(ACCOUNT_TYPE_CLAIM, ((byte)accountType).ToString(CultureInfo.InvariantCulture))
        ];

        JwtSecurityToken token = new(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: issuedAtUtc,
            expires: issuedAtUtc.AddHours(1),
            signingCredentials: _signingCredentials);

        token.Header[JwtHeaderParameterNames.Kid] = _options.ActiveKeyId;
        token.Header[JwtHeaderParameterNames.Typ] = "JWT";
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public void Dispose()
    {
        _privateKey.Dispose();
    }
}