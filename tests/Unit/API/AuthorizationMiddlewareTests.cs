using System.Reflection;
using System.Text.Encodings.Web;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Mycroft.Server.Controllers;
using Xunit;
using Task = System.Threading.Tasks.Task;

namespace Mycroft.Server.UnitTests.API;

public sealed class AuthorizationMiddlewareTests
{
    [Theory]
    [InlineData(typeof(CalendarController), nameof(CalendarController.GetTasksAsync))]
    [InlineData(typeof(TasksController), nameof(TasksController.RescheduleTaskDueDateAsync))]
    public async Task AuthorizationMiddleware_ShouldReturnUnauthorized_WhenControllerRequiresAuthentication(
        Type controllerType,
        string actionName)
    {
        MethodInfo action = controllerType.GetMethod(actionName)
            ?? throw new InvalidOperationException($"Action '{actionName}' was not found.");
        AuthorizeAttribute[] authorizeMetadata = controllerType
            .GetCustomAttributes<AuthorizeAttribute>(inherit: true)
            .Concat(action.GetCustomAttributes<AuthorizeAttribute>(inherit: true))
            .ToArray();
        authorizeMetadata.Should().NotBeEmpty();

        ServiceCollection services = new();
        services.AddLogging();
        services.AddRouting();
        services
            .AddAuthentication("NoResult")
            .AddScheme<AuthenticationSchemeOptions, NoResultAuthenticationHandler>("NoResult", _ => { });
        services.AddAuthorization();
        using ServiceProvider serviceProvider = services.BuildServiceProvider();

        ApplicationBuilder application = new(serviceProvider);
        application.UseAuthentication();
        application.UseAuthorization();
        application.Run(context =>
        {
            context.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        });

        DefaultHttpContext httpContext = new()
        {
            RequestServices = serviceProvider
        };
        httpContext.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(authorizeMetadata.Cast<object>().ToArray()),
            actionName));

        await application.Build()(httpContext);

        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    }

    private sealed class NoResultAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }
    }
}
