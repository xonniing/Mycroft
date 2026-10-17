using System.Security.Cryptography;
using FluentAssertions;
using Mycroft.Server.Infrastructure.Security;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Security;

public sealed class JwtOptionsTests
{
    [Fact]
    public void CreateActivePrivateKey_ShouldImportConfiguredRsaPrivateKey()
    {
        using RSA rsa = RSA.Create(3072);
        JwtOptions options = CreateOptions(rsa.ExportRSAPrivateKeyPem());

        using RSA activeKey = options.CreateActivePrivateKey();

        activeKey.KeySize.Should().BeGreaterThanOrEqualTo(3072);
        activeKey.ExportParameters(true).D.Should().NotBeNull();
    }

    [Fact]
    public void CreateValidationKeys_ShouldAcceptPublicPreviousKey()
    {
        using RSA activeKey = RSA.Create(3072);
        using RSA previousKey = RSA.Create(3072);
        JwtOptions options = CreateOptions(
            activeKey.ExportRSAPrivateKeyPem(),
            new Dictionary<string, string> { ["previous"] = previousKey.ExportRSAPublicKeyPem() });

        IReadOnlyList<Microsoft.IdentityModel.Tokens.SecurityKey> keys = options.CreateValidationKeys();

        keys.Should().HaveCount(2);
        keys.Select(key => key.KeyId).Should().ContainInOrder("active", "previous");
    }

    [Fact]
    public void CreateValidationKeys_ShouldRejectPreviousPrivateKey()
    {
        using RSA activeKey = RSA.Create(3072);
        using RSA previousKey = RSA.Create(3072);
        JwtOptions options = CreateOptions(
            activeKey.ExportRSAPrivateKeyPem(),
            new Dictionary<string, string> { ["previous"] = previousKey.ExportRSAPrivateKeyPem() });

        Action createKeys = () => options.CreateValidationKeys();

        createKeys.Should().Throw<InvalidOperationException>()
            .WithMessage("Previous JWT keys must be public RSA keys of at least 3072 bits.");
    }

    [Fact]
    public void CreateValidationKeys_ShouldRejectKeyIdThatMatchesActiveKey()
    {
        using RSA activeKey = RSA.Create(3072);
        using RSA previousKey = RSA.Create(3072);
        JwtOptions options = CreateOptions(
            activeKey.ExportRSAPrivateKeyPem(),
            new Dictionary<string, string> { ["active"] = previousKey.ExportRSAPublicKeyPem() });

        Action createKeys = () => options.CreateValidationKeys();

        createKeys.Should().Throw<InvalidOperationException>()
            .WithMessage("Previous JWT public key configuration is invalid.");
    }

    [Fact]
    public void CreateActivePrivateKey_ShouldRejectRsaKeySmallerThan3072Bits()
    {
        using RSA weakKey = RSA.Create(2048);
        JwtOptions options = CreateOptions(weakKey.ExportRSAPrivateKeyPem());

        Action createKey = () => options.CreateActivePrivateKey();

        createKey.Should().Throw<InvalidOperationException>()
            .WithMessage("The active JWT key must be an RSA private key of at least 3072 bits.");
    }

    private static JwtOptions CreateOptions(
        string activePrivateKeyPem,
        Dictionary<string, string>? previousPublicKeys = null)
    {
        return new JwtOptions
        {
            Issuer = "https://issuer.example.test",
            Audience = "mycroft-api",
            ActiveKeyId = "active",
            ActivePrivateKeyPem = activePrivateKeyPem,
            PreviousPublicKeys = previousPublicKeys ?? []
        };
    }
}