using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Controllers;
using System.Reflection;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class IdentityControllerTests
{
    [Fact]
    public async Task LoginAsync_ShouldReturnIssuedAccessToken()
    {
        LoginRequest request = new("person@example.com", "password");
        AuthenticationResponse response = new("issued-access-token");
        Mock<IAuthenticationService> authentication = new();
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        authentication.Setup(service => service.AuthenticateAsync(request, cancellationToken)).ReturnsAsync(response);
        IdentityController controller = new(authentication.Object);

        ActionResult<AuthenticationResponse> result = await controller.LoginAsync(request, cancellationToken);

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().Be(response);
        authentication.Verify(service => service.AuthenticateAsync(request, cancellationToken), Times.Once);
        authentication.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnGenericUnauthorizedProblem()
    {
        LoginRequest request = new("person@example.com", "wrong");
        Mock<IAuthenticationService> authentication = new();
        authentication.Setup(service => service.AuthenticateAsync(request, CancellationToken.None))
            .ThrowsAsync(new AuthenticationRejectedException());
        IdentityController controller = new(authentication.Object);

        ActionResult<AuthenticationResponse> result = await controller.LoginAsync(request, CancellationToken.None);
        UnauthorizedObjectResult unauthorized = result.Result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        ProblemDetails details = unauthorized.Value.Should().BeOfType<ProblemDetails>().Subject;

        unauthorized.StatusCode.Should().Be(401);
        details.Title.Should().Be("Usuario no autorizado");
        details.Status.Should().Be(401);
    }

    [Fact]
    public async Task LoginAsync_ShouldMapValidationExceptionToBadRequest()
    {
        LoginRequest request = new("invalid-email", "password");
        Mock<IAuthenticationService> authentication = new();
        authentication.Setup(service => service.AuthenticateAsync(request, CancellationToken.None))
            .ThrowsAsync(new ValidationException([new ValidationFailure("Email", "Email is invalid.")]));
        IdentityController controller = new(authentication.Object);

        ActionResult<AuthenticationResponse> result = await controller.LoginAsync(request, CancellationToken.None);
        BadRequestObjectResult badRequest = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        ValidationProblemDetails details = badRequest.Value.Should().BeOfType<ValidationProblemDetails>().Subject;

        badRequest.StatusCode.Should().Be(400);
        details.Errors.Should().ContainKey("Email");
    }

    [Fact]
    public void Controller_ShouldExposeOnlyAnonymousLoginPostRoute()
    {
        Type controllerType = typeof(IdentityController);
        MethodInfo[] postActions = controllerType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttribute<HttpPostAttribute>() is not null)
            .ToArray();

        controllerType.GetCustomAttribute<AllowAnonymousAttribute>().Should().NotBeNull();
        controllerType.GetCustomAttribute<AuthorizeAttribute>().Should().BeNull();
        postActions.Should().ContainSingle();
        postActions[0].GetCustomAttribute<HttpPostAttribute>()!.Template.Should().Be("login");
    }
}