using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Integrations.Email;
using Mycroft.Server.Infrastructure.Persistence.Repositories.Identity;
using Mycroft.Server.Infrastructure.Repositories.Identity;
using Mycroft.Server.Infrastructure.Security;

namespace Mycroft.Server.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<OtpSecurityOptions>()
            .Bind(configuration.GetSection(OtpSecurityOptions.SectionName))
            .Validate(IsOtpSecurityOptionsValid, "A valid OTP HMAC key of at least 32 bytes is required.")
            .ValidateOnStart();

        services.AddOptions<SmtpEmailOptions>()
            .Bind(configuration.GetSection(SmtpEmailOptions.SectionName))
            .Validate(IsSmtpEmailOptionsValid, "Valid SMTP settings with TLS are required.")
            .ValidateOnStart();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(IsJwtOptionsValid, "Valid JWT issuer, audience and RSA key configuration are required.")
            .ValidateOnStart();

        services.AddScoped<SqlServerAuthenticationChallengeLock>();
        services.AddScoped<IAuthenticationChallengeRepository, AuthenticationChallengeRepository>();
        services.AddScoped<IUserAuthenticationRepository, UserAuthenticationRepository>();
        services.AddSingleton<IPasswordVerifier, BcryptPasswordVerifier>();
        services.AddSingleton<IOtpCodeGenerator, SecureOtpCodeGenerator>();
        services.AddSingleton<IOtpCodeProtector, HmacOtpCodeProtector>();
        services.AddSingleton<IEmailService, SmtpEmailService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        return services;
    }

    private static bool IsOtpSecurityOptionsValid(OtpSecurityOptions options)
    {
        try
        {
            _ = options.GetHmacKey();
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static bool IsSmtpEmailOptionsValid(SmtpEmailOptions options)
    {
        bool hasUserName = !string.IsNullOrWhiteSpace(options.UserName);
        bool hasPassword = !string.IsNullOrWhiteSpace(options.Password);

        return !string.IsNullOrWhiteSpace(options.Host)
            && options.Port is >= 1 and <= 65535
            && !string.IsNullOrWhiteSpace(options.FromAddress)
            && options.EnableSsl
            && hasUserName == hasPassword;
    }

    private static bool IsJwtOptionsValid(JwtOptions options)
    {
        try
        {
            options.Validate();
            return true;
        }
        catch (Exception exception) when (exception is InvalidOperationException or CryptographicException)
        {
            return false;
        }
    }
}
