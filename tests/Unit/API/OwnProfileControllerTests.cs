using System.Reflection;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Controllers;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class OwnProfileControllerTests
{
    [Fact]
    public void Controller_ShouldRequireAuthenticationAndUseTheApprovedProfileRoute()
    {
        Type controllerType = typeof(OwnProfileController);
        AuthorizeAttribute? authorization = controllerType.GetCustomAttribute<AuthorizeAttribute>();
        RouteAttribute? route = controllerType.GetCustomAttribute<RouteAttribute>();

        authorization.Should().NotBeNull();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/v1/profile");
    }

    [Fact]
    public void Actions_ShouldDeclareTheApprovedHttpResponses()
    {
        MethodInfo getAction = typeof(OwnProfileController).GetMethod("GetOwnProfileAsync")!;
        MethodInfo patchAction = typeof(OwnProfileController).GetMethod("UpdateOwnProfileAsync")!;
        IEnumerable<int> getStatuses = getAction.GetCustomAttributes<ProducesResponseTypeAttribute>()
            .Select(attribute => attribute.StatusCode);
        IEnumerable<int> patchStatuses = patchAction.GetCustomAttributes<ProducesResponseTypeAttribute>()
            .Select(attribute => attribute.StatusCode);

        getStatuses.Should().Contain(StatusCodes.Status200OK).And.Contain(StatusCodes.Status401Unauthorized);
        patchStatuses.Should()
            .Contain(StatusCodes.Status200OK)
            .And.Contain(StatusCodes.Status400BadRequest)
            .And.Contain(StatusCodes.Status401Unauthorized);
    }
}