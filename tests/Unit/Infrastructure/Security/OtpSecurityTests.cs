using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Mycroft.Server.Infrastructure.Security;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Security;

public sealed class OtpSecurityTests
{
    [Fact]
    public void SecureOtpCodeGenerator_ShouldReturnSixAsciiDigits()
    {
        SecureOtpCodeGenerator generator = new();

        string[] codes = Enumerable.Range(0, 25).Select(_ => generator.GenerateCode()).ToArray();

        codes.Should().OnlyContain(code => Regex.IsMatch(code, "^[0-9]{6}$"));
    }

    [Fact]
    public void HmacOtpCodeProtector_ShouldVerifyOnlyTheOriginalCode()
    {
        HmacOtpCodeProtector protector = CreateProtector();
        string digest = protector.ComputeDigest("001234");

        digest.Should().NotBe("001234");
        protector.Verify("001234", digest).Should().BeTrue();
        protector.Verify("001235", digest).Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("12345A")]
    [InlineData("１２３４５６")]
    public void HmacOtpCodeProtector_ShouldRejectInvalidCodes(string code)
    {
        HmacOtpCodeProtector protector = CreateProtector();

        Action compute = () => protector.ComputeDigest(code);

        compute.Should().Throw<ArgumentException>();
        protector.Verify(code, "valid-looking-digest").Should().BeFalse();
    }

    [Theory]
    [InlineData("not-base64")]
    [InlineData("")]
    [InlineData("AQ==")]
    public void HmacOtpCodeProtector_ShouldRejectMalformedDigests(string digest)
    {
        HmacOtpCodeProtector protector = CreateProtector();

        protector.Verify("001234", digest).Should().BeFalse();
    }

    [Fact]
    public void BcryptPasswordVerifier_ShouldAcceptMatchingPasswordAndRejectWrongPassword()
    {
        BcryptPasswordVerifier verifier = new();
        string passwordHash = BCrypt.Net.BCrypt.HashPassword("correct-password", workFactor: 4);

        verifier.Verify("correct-password", passwordHash).Should().BeTrue();
        verifier.Verify("wrong-password", passwordHash).Should().BeFalse();
    }

    [Theory]
    [InlineData("", "$2a$04$invalid")]
    [InlineData("password", "not-a-bcrypt-hash")]
    public void BcryptPasswordVerifier_ShouldRejectEmptyOrMalformedInputs(string password, string passwordHash)
    {
        BcryptPasswordVerifier verifier = new();

        verifier.Verify(password, passwordHash).Should().BeFalse();
    }

    private static HmacOtpCodeProtector CreateProtector()
    {
        OtpSecurityOptions options = new()
        {
            HmacKeyBase64 = Convert.ToBase64String(Enumerable.Range(0, 32).Select(value => (byte)value).ToArray())
        };
        return new HmacOtpCodeProtector(Options.Create(options));
    }
}