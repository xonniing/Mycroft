using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Mycroft.Server.Application.Ports.Identity;

namespace Mycroft.Server.Infrastructure.Security;

internal sealed class HmacOtpCodeProtector : IOtpCodeProtector
{
    private readonly byte[] _key;

    public HmacOtpCodeProtector(IOptions<OtpSecurityOptions> options)
    {
        _key = options.Value.GetHmacKey();
    }

    public string ComputeDigest(string code)
    {
        if (!IsSixDigitCode(code))
        {
            throw new ArgumentException("OTP code must contain exactly six ASCII digits.", nameof(code));
        }

        byte[] digest = HMACSHA256.HashData(_key, Encoding.ASCII.GetBytes(code));
        return Convert.ToBase64String(digest);
    }

    public bool Verify(string code, string digest)
    {
        if (!IsSixDigitCode(code) || string.IsNullOrWhiteSpace(digest))
        {
            return false;
        }

        byte[] expectedDigest;
        try
        {
            expectedDigest = Convert.FromBase64String(digest);
        }
        catch (FormatException)
        {
            return false;
        }

        if (expectedDigest.Length != 32)
        {
            return false;
        }

        byte[] actualDigest = HMACSHA256.HashData(_key, Encoding.ASCII.GetBytes(code));
        return CryptographicOperations.FixedTimeEquals(actualDigest, expectedDigest);
    }

    private static bool IsSixDigitCode(string? code)
    {
        return code is { Length: 6 } && code.All(character => character is >= '0' and <= '9');
    }
}