using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Application.Ports;
using Mycroft.Server.Application.Ports.Dashboard;
using Mycroft.Server.Application.Ports.Calendar;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Infrastructure.Attachments;
using Mycroft.Server.Infrastructure.Persistence;
using Mycroft.Server.Infrastructure.Persistence.Repositories.CoreTracking;
using Mycroft.Server.Infrastructure.Persistence.Repositories.CrossCutting;
using Mycroft.Server.Infrastructure.Persistence.Repositories.Workspace;
using Mycroft.Server.Infrastructure.Repositories.Dashboard;
using Mycroft.Server.Infrastructure.Repositories.Identity;
using Mycroft.Server.Infrastructure.Repositories.Workspace;
using Mycroft.Server.Infrastructure.Repositories.Tasks;
using Mycroft.Server.Infrastructure.Repositories.CoreTracking;
using Mycroft.Server.Infrastructure.Security;
using Mycroft.Server.Infrastructure.Services;
using Mycroft.Server.Infrastructure.Services.CoreTracking;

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

        services.AddOptions<AttachmentStorageOptions>()
            .Bind(configuration.GetSection(AttachmentStorageOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.DirectoryPath),
                "An attachment storage directory must be configured.")
            .ValidateOnStart();

        services.AddOptions<TimeTrackingOptions>()
            .Bind(configuration.GetSection(TimeTrackingOptions.SectionName))
            .Validate(IsTimeTrackingOptionsValid, "A valid server time zone ID must be configured for time tracking.")
            .ValidateOnStart();

        services.AddScoped<IUserAuthenticationRepository, UserAuthenticationRepository>();
        services.AddScoped<IUserRegistrationRepository, UserRegistrationRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<ITimeEntryRepository, TimeEntryRepository>();
        services.AddScoped<IUserAbsenceRepository, UserAbsenceRepository>();
        services.AddScoped<ITimeTrackingReadRepository, TimeTrackingReadRepository>();
        services.AddScoped<SqlServerUserTrackingLock>();
        services.AddScoped<UserTrackingTransactionExecutor>();
        services.AddScoped<ITrackingTaskReadRepository, TrackingTaskReadRepository>();
        services.AddSingleton<ITimeZoneProvider, ConfiguredTimeZoneProvider>();
        services.AddScoped<IAttachmentRepository, AttachmentRepository>();
        services.AddScoped<ICommentQueryRepository, CommentQueryRepository>();
        services.AddScoped<IDashboardReadRepository, DashboardReadRepository>();
        services.AddScoped<ICalendarTaskReadRepository, CalendarTaskReadRepository>();
        services.AddScoped<IActivityFeedReadRepository, ActivityFeedReadRepository>();
        services.AddScoped<IUserDirectoryReadRepository, UserDirectoryReadRepository>();
        services.AddScoped<IOwnProfileRepository, OwnProfileRepository>();
        services.AddScoped<IOwnProfileReadRepository, OwnProfileReadRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ITaskStatusRepository, TaskStatusRepository>();
        services.AddScoped<ITaskTrashRepository, TaskTrashRepository>();
        services.AddHostedService<TaskPurgeService>();
        services.AddScoped<ITaskTrashReadRepository, TaskTrashReadRepository>();
        services.AddScoped<ITaskReadRepository, TaskReadRepository>();
        services.AddScoped<ITaskHistoryReadRepository, TaskHistoryReadRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectReadRepository, ProjectReadRepository>();
        services.AddScoped<IAttachmentStorage, VolumeAttachmentStorage>();
        services.AddSingleton<IAttachmentContentInspector, MagicNumberFileInspector>();
        services.AddScoped<IActivityFeedRepository, ActivityFeedRepository>();
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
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

    private static bool IsTimeTrackingOptionsValid(TimeTrackingOptions options)
    {
        try
        {
            options.Validate();
            return true;
        }
        catch (Exception exception) when (exception is InvalidOperationException
            or TimeZoneNotFoundException
            or InvalidTimeZoneException)
        {
            return false;
        }
    }
}
