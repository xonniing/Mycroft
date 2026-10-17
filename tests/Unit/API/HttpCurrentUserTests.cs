using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Services.Identity;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class HttpCurrentUserTests
{
    [Fact]
    public void Claims_ShouldExposeAuthenticatedUserContext()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        HttpCurrentUser currentUser = CreateCurrentUser(
            new Claim("UserId", userId.ToString()),
            new Claim("OrganizationId", organizationId.ToString()),
            new Claim("Role", "2"),
            new Claim("AccountType", "1"));

        currentUser.UserId.Should().Be(userId);
        currentUser.OrganizationId.Should().Be(organizationId);
        currentUser.Role.Should().Be(UserRole.Manager);
        currentUser.AccountType.Should().Be(AccountType.Corporate);
    }

    [Fact]
    public void UserId_ShouldRejectUnauthenticatedPrincipal()
    {
        HttpContext context = new DefaultHttpContext();
        context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("UserId", Guid.NewGuid().ToString())]));
        HttpCurrentUser currentUser = new(new HttpContextAccessor { HttpContext = context });

        Action getUserId = () => _ = currentUser.UserId;

        getUserId.Should().Throw<UnauthorizedAccessException>()
            .WithMessage("The current request is not authenticated.");
    }

    [Fact]
    public void UserId_ShouldRejectMalformedIdentifierClaim()
    {
        HttpCurrentUser currentUser = CreateCurrentUser(
            new Claim("UserId", "not-a-guid"),
            new Claim("OrganizationId", Guid.NewGuid().ToString()),
            new Claim("Role", "1"),
            new Claim("AccountType", "1"));

        Action getUserId = () => _ = currentUser.UserId;

        getUserId.Should().Throw<UnauthorizedAccessException>()
            .WithMessage("The authenticated principal has an invalid 'UserId' claim.");
    }

    [Theory]
    [InlineData("Role", "0")]
    [InlineData("Role", "256")]
    [InlineData("AccountType", "not-a-number")]
    public void EnumClaim_ShouldRejectMissingOrUndefinedValues(string claimType, string value)
    {
        List<Claim> claims =
        [
            new Claim("UserId", Guid.NewGuid().ToString()),
            new Claim("OrganizationId", Guid.NewGuid().ToString()),
            new Claim("Role", "1"),
            new Claim("AccountType", "1")
        ];
        claims.RemoveAll(claim => claim.Type == claimType);
        claims.Add(new Claim(claimType, value));
        HttpCurrentUser currentUser = CreateCurrentUser([.. claims]);

        Action readClaim = claimType == "Role"
            ? () => _ = currentUser.Role
            : () => _ = currentUser.AccountType;

        readClaim.Should().Throw<UnauthorizedAccessException>();
    }

    private static HttpCurrentUser CreateCurrentUser(params Claim[] claims)
    {
        HttpContext context = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"))
        };
        return new HttpCurrentUser(new HttpContextAccessor { HttpContext = context });
    }
}