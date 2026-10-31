using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure.Repositories.Identity;
using Mycroft.Server.Infrastructure.Security;

namespace Mycroft.Server.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(IsJwtOptionsValid, "Valid JWT issuer, audience and RSA key configuration are required.")
            .ValidateOnStart();

        services.AddScoped<IUserAuthenticationRepository, UserAuthenticationRepository>();
        services.AddScoped<IUserRegistrationRepository, UserRegistrationRepository>();
        services.AddSingleton<IPasswordVerifier, BcryptPasswordVerifier>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        return services;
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
