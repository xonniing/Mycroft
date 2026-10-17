namespace Mycroft.Server.Infrastructure.Security;

public sealed class OtpSecurityOptions
{
    public const string SectionName = "Authentication:Otp";
    private const int MINIMUM_HMAC_KEY_LENGTH = 32;

    public string HmacKeyBase64 { get; init; } = string.Empty;

    public byte[] GetHmacKey()
    {
        byte[] key;
        try
        {
            key = Convert.FromBase64String(HmacKeyBase64);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("A valid OTP HMAC key must be configured.", exception);
        }

        if (key.Length < MINIMUM_HMAC_KEY_LENGTH)
        {
            throw new InvalidOperationException("The OTP HMAC key must contain at least 32 bytes.");
        }

        return key;
    }
}