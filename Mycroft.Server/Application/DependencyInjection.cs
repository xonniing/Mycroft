using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Validators.Identity;

namespace Mycroft.Server.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IOtpVerificationService, OtpVerificationService>();

        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<VerifyOtpRequest>, VerifyOtpRequestValidator>();
        services.AddScoped<IValidator<ResendOtpRequest>, ResendOtpRequestValidator>();

        services.AddSingleton(TimeProvider.System);

        return services;
    }
}