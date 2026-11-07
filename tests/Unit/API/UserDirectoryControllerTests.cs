using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Controllers;
using System.Reflection;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class UserDirectoryControllerTests
{
    [Fact]
    public async Task SearchAsync_ShouldReturnPagedResponseAndDelegateRequest()
    {
        UserDirectorySearchRequest request = new("Ada", 2);
        UserDirectorySearchResponse response = new(
            [new UserDirectoryItemResponse(Guid.NewGuid(), "Ada Lovelace")],
            2,
            20,
            23);
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IUserDirectoryService> service = new();
        service.Setup(service => service.SearchAsync(request, cancellationToken)).ReturnsAsync(response);
        UserDirectoryController controller = new(service.Object);

        ActionResult<UserDirectorySearchResponse> result = await controller.SearchAsync(request, cancellationToken);

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().Be(response);
        service.Verify(service => service.SearchAsync(request, cancellationToken), Times.Once);
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnEmptyPageAsSuccess()
    {
        UserDirectorySearchRequest request = new("nobody", 1);
        UserDirectorySearchResponse response = new([], 1, 20, 0);
        Mock<IUserDirectoryService> service = new();
        service.Setup(service => service.SearchAsync(request, CancellationToken.None)).ReturnsAsync(response);
        UserDirectoryController controller = new(service.Object);

        ActionResult<UserDirectorySearchResponse> result = await controller.SearchAsync(request, CancellationToken.None);

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().Be(response);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNotFoundWhenPersonIsUnavailable()
    {
        Guid userId = Guid.NewGuid();
        Mock<IUserDirectoryService> service = new();
        service.Setup(service => service.GetByIdAsync(userId, CancellationToken.None))
            .ReturnsAsync((UserDirectoryItemResponse?)null);
        UserDirectoryController controller = new(service.Object);

        ActionResult<UserDirectoryItemResponse> result = await controller.GetByIdAsync(userId, CancellationToken.None);

        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public void Controller_ShouldRequireAuthorizationAndExposeNoOrganizationParameter()
    {
        Type controllerType = typeof(UserDirectoryController);
        ParameterInfo[] parameters = controllerType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .SelectMany(method => method.GetParameters())
            .ToArray();

        controllerType.GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
        controllerType.GetCustomAttribute<RouteAttribute>()!.Template.Should().Be("api/v1/users/directory");
        parameters.Should().NotContain(parameter => parameter.Name == "organizationId");
        controllerType.GetMethod(nameof(UserDirectoryController.SearchAsync))!
            .GetCustomAttribute<HttpGetAttribute>()!.Template.Should().BeNull();
        controllerType.GetMethod(nameof(UserDirectoryController.GetByIdAsync))!
            .GetCustomAttribute<HttpGetAttribute>()!.Template.Should().Be("{userId:guid}");
    }
}