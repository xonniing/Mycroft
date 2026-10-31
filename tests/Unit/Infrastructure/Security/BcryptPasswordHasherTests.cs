using FluentAssertions;
using Mycroft.Server.Infrastructure.Security;
using System.Globalization;
using System.Text.RegularExpressions;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Security;

public sealed class BcryptPasswordHasherTests
{
    [Fact]
    public void Hash_ShouldUseCostAtLeastTwelveAndProduceVerifiableHash()
    {
        const string password = "ValidPass1!";
        BcryptPasswordHasher hasher = new();

        string passwordHash = hasher.Hash(password);
        Match costMatch = Regex.Match(passwordHash, @"^\$2[aby]\$(\d{2})\$");

        passwordHash.Should().NotBe(password);
        costMatch.Success.Should().BeTrue();
        int.Parse(costMatch.Groups[1].Value, CultureInfo.InvariantCulture).Should().BeGreaterThanOrEqualTo(12);
        new BcryptPasswordVerifier().Verify(password, passwordHash).Should().BeTrue();
        new BcryptPasswordVerifier().Verify("wrong-password", passwordHash).Should().BeFalse();
    }
}