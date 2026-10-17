using System.Globalization;
using System.Security.Cryptography;
using Mycroft.Server.Application.Ports.Identity;

namespace Mycroft.Server.Infrastructure.Security;

internal sealed class SecureOtpCodeGenerator : IOtpCodeGenerator
{
    public string GenerateCode()
    {
        return RandomNumberGenerator.GetInt32(1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }
}