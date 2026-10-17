using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace Mycroft.Server.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Authentication:Jwt";
    private const int MINIMUM_RSA_KEY_SIZE = 3072;

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string ActiveKeyId { get; init; } = string.Empty;
    public string ActivePrivateKeyPem { get; init; } = string.Empty;
    public Dictionary<string, string> PreviousPublicKeys { get; init; } = [];

    public RSA CreateActivePrivateKey()
    {
        ValidateIdentifiers();

        RSA rsa = RSA.Create();
        try
        {
            rsa.ImportFromPem(ActivePrivateKeyPem);
            if (rsa.KeySize < MINIMUM_RSA_KEY_SIZE || rsa.ExportParameters(true).D is null)
            {
                throw new InvalidOperationException("The active JWT key must be an RSA private key of at least 3072 bits.");
            }

            return rsa;
        }
        catch
        {
            rsa.Dispose();
            throw;
        }
    }

    public IReadOnlyList<SecurityKey> CreateValidationKeys()
    {
        List<SecurityKey> keys = [];
        RSA activeKey = CreateActivePrivateKey();
        keys.Add(new RsaSecurityKey(activeKey.ExportParameters(false)) { KeyId = ActiveKeyId });
        activeKey.Dispose();

        foreach ((string keyId, string publicKeyPem) in PreviousPublicKeys)
        {
            if (string.IsNullOrWhiteSpace(keyId)
                || keyId == ActiveKeyId
                || string.IsNullOrWhiteSpace(publicKeyPem))
            {
                throw new InvalidOperationException("Previous JWT public key configuration is invalid.");
            }

            RSA previousKey = RSA.Create();
            try
            {
                previousKey.ImportFromPem(publicKeyPem);
                RSAParameters publicParameters = previousKey.ExportParameters(false);
                bool containsPrivateKey;
                try
                {
                    containsPrivateKey = previousKey.ExportParameters(true).D is not null;
                }
                catch (CryptographicException)
                {
                    containsPrivateKey = false;
                }

                if (previousKey.KeySize < MINIMUM_RSA_KEY_SIZE || containsPrivateKey)
                {
                    throw new InvalidOperationException("Previous JWT keys must be public RSA keys of at least 3072 bits.");
                }

                keys.Add(new RsaSecurityKey(publicParameters) { KeyId = keyId });
            }
            finally
            {
                previousKey.Dispose();
            }
        }

        return keys;
    }

    public void Validate()
    {
        ValidateIdentifiers();

        using RSA activeKey = CreateActivePrivateKey();
        _ = CreateValidationKeys();
    }

    private void ValidateIdentifiers()
    {
        if (string.IsNullOrWhiteSpace(Issuer)
            || string.IsNullOrWhiteSpace(Audience)
            || string.IsNullOrWhiteSpace(ActiveKeyId)
            || string.IsNullOrWhiteSpace(ActivePrivateKeyPem))
        {
            throw new InvalidOperationException("JWT issuer, audience and active signing key configuration are required.");
        }
    }
}