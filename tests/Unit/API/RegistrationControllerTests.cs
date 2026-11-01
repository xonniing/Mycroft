using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Controllers;
using System.Reflection;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class RegistrationControllerTests
{
    [Fact]
    public async Task RegisterAsync_ShouldReturnNoContentAfterSuccessfulRegistration()
    {
        RegisterRequest request = new("Example Person", "person@example.com", "ValidPass1!");
        Mock<IRegistrationService> registrationService = new();
        registrationService.Setup(service => service.RegisterAsync(request, CancellationToken.None))
            .ReturnsAsync(RegistrationResult.Created);
        RegistrationController controller = new(registrationService.Object);

        IActionResult result = await controller.RegisterAsync(request, CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        registrationService.Verify(service => service.RegisterAsync(request, CancellationToken.None), Times.Once);
        registrationService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnFieldValidationErrors()
    {
        RegisterRequest request = new("", "person@example.com", "ValidPass1!");
        Mock<IRegistrationService> registrationService = new();
        registrationService.Setup(service => service.RegisterAsync(request, CancellationToken.None))
            .ThrowsAsync(new ValidationException([new ValidationFailure("FullName", "Full name is required.")]));
        RegistrationController controller = new(registrationService.Object);

        IActionResult result = await controller.RegisterAsync(request, CancellationToken.None);
        BadRequestObjectResult badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        ValidationProblemDetails details = badRequest.Value.Should().BeOfType<ValidationProblemDetails>().Subject;

        badRequest.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        details.Errors.Should().ContainKey(nameof(RegisterRequest.FullName));
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnConflictProblemForActiveEmail()
    {
        RegisterRequest request = new("Example Person", "person@example.com", "ValidPass1!");
        Mock<IRegistrationService> registrationService = new();
        registrationService.Setup(service => service.RegisterAsync(request, CancellationToken.None))
            .ReturnsAsync(RegistrationResult.EmailAlreadyRegistered);
        RegistrationController controller = new(registrationService.Object);

        IActionResult result = await controller.RegisterAsync(request, CancellationToken.None);

        ObjectResult conflict = result.Should().BeOfType<ObjectResult>().Subject;
        ProblemDetails details = conflict.Value.Should().BeOfType<ProblemDetails>().Subject;

        conflict.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflict.ContentTypes.Should().Contain("application/problem+json");
        details.Status.Should().Be(StatusCodes.Status409Conflict);
        details.Extensions.Should().ContainKey("code").WhoseValue.Should().Be("email_already_registered");
    }

    [Fact]
    public void Controller_ShouldExposeAnonymousRegistrationPostRoute()
    {
        Type controllerType = typeof(RegistrationController);
        MethodInfo[] postActions = controllerType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttribute<HttpPostAttribute>() is not null)
            .ToArray();

        controllerType.GetCustomAttribute<AllowAnonymousAttribute>().Should().NotBeNull();
        postActions.Should().ContainSingle();
        postActions[0].GetCustomAttribute<HttpPostAttribute>()!.Template.Should().Be("register");
        controllerType.GetCustomAttribute<RouteAttribute>()!.Template.Should().Be("api/v1/identity");
    }
}