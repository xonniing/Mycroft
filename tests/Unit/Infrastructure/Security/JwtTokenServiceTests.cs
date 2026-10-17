using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Infrastructure.Security;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Security;

public sealed class JwtTokenServiceTests
{
    [Fact]
    public void CreateAccessToken_ShouldIssueOneHourRs256TokenWithFourFunctionalClaims()
    {
        using RSA rsa = RSA.Create(3072);
        JwtOptions options = new()
        {
            Issuer = "https://issuer.example.test",
            Audience = "mycroft-api",
            ActiveKeyId = "key-2026-10",
            ActivePrivateKeyPem = rsa.ExportRSAPrivateKeyPem()
        };
        using JwtTokenService service = new(Options.Create(options));
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();

        string tokenText = service.CreateAccessToken(userId, organizationId, UserRole.Manager, AccountType.Personal);
        JwtSecurityToken token = new JwtSecurityTokenHandler().ReadJwtToken(tokenText);

        token.Header.Alg.Should().Be("RS256");
        token.Header.Kid.Should().Be("key-2026-10");
        token.Issuer.Should().Be("https://issuer.example.test");
        token.Audiences.Should().ContainSingle().Which.Should().Be("mycroft-api");
        (token.ValidTo - token.ValidFrom).Should().Be(TimeSpan.FromHours(1));
        string[] functionalClaimTypes = ["UserId", "OrganizationId", "Role", "AccountType"];
        token.Claims.Where(claim => functionalClaimTypes.Contains(claim.Type)).Should().HaveCount(4);
        token.Claims.Where(claim => functionalClaimTypes.Contains(claim.Type)).Select(claim => claim.Type)
            .Should().BeEquivalentTo(functionalClaimTypes);
        token.Claims.Should().ContainSingle(claim => claim.Type == "UserId" && claim.Value == userId.ToString());
        token.Claims.Should().ContainSingle(claim => claim.Type == "OrganizationId" && claim.Value == organizationId.ToString());
        token.Claims.Should().ContainSingle(claim => claim.Type == "Role" && claim.Value == "2");
        token.Claims.Should().ContainSingle(claim => claim.Type == "AccountType" && claim.Value == "2");

        using RSA publicKey = RSA.Create();
        publicKey.ImportFromPem(rsa.ExportRSAPublicKeyPem());
        ClaimsPrincipal principal = new JwtSecurityTokenHandler().ValidateToken(
            tokenText,
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = options.Issuer,
                ValidateAudience = true,
                ValidAudience = options.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new RsaSecurityKey(publicKey.ExportParameters(false)),
                ValidateLifetime = true
            },
            out _);
        principal.Identity!.IsAuthenticated.Should().BeTrue();
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void CreateAccessToken_ShouldRejectEmptyIdentifiers(bool emptyUserId, bool emptyOrganizationId)
    {
        using RSA rsa = RSA.Create(3072);
        JwtOptions options = new()
        {
            Issuer = "issuer",
            Audience = "audience",
            ActiveKeyId = "active",
            ActivePrivateKeyPem = rsa.ExportRSAPrivateKeyPem()
        };
        using JwtTokenService service = new(Options.Create(options));
        Guid userId = emptyUserId ? Guid.Empty : Guid.NewGuid();
        Guid organizationId = emptyOrganizationId ? Guid.Empty : Guid.NewGuid();

        Action createToken = () => service.CreateAccessToken(userId, organizationId, UserRole.Employee, AccountType.Corporate);

        createToken.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CreateAccessToken_ShouldRejectUndefinedEnumValues()
    {
        using RSA rsa = RSA.Create(3072);
        JwtOptions options = new()
        {
            Issuer = "issuer",
            Audience = "audience",
            ActiveKeyId = "active",
            ActivePrivateKeyPem = rsa.ExportRSAPrivateKeyPem()
        };
        using JwtTokenService service = new(Options.Create(options));

        Action createToken = () => service.CreateAccessToken(
            Guid.NewGuid(), Guid.NewGuid(), (UserRole)99, AccountType.Corporate);

        createToken.Should().Throw<ArgumentOutOfRangeException>();
    }
}