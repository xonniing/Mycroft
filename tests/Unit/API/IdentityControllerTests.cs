using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentValidation.Results;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Controllers;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class IdentityControllerTests
{
    [Fact]
    public async Task LoginAsync_ShouldReturnChallengeWithoutToken()
    {
        LoginRequest request = new("person@example.com", "password");
        OtpChallengeResponse response = new(Guid.NewGuid());
        Mock<IAuthenticationService> authentication = new();
        Mock<IOtpVerificationService> otp = new();
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        authentication.Setup(service => service.LoginAsync(request, cancellationToken)).ReturnsAsync(response);
        IdentityController controller = new(authentication.Object, otp.Object);

        ActionResult<OtpChallengeResponse> result = await controller.LoginAsync(request, cancellationToken);

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().Be(response);
        authentication.Verify(service => service.LoginAsync(request, cancellationToken), Times.Once);
        otp.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnGenericUnauthorizedProblem()
    {
        LoginRequest request = new("person@example.com", "wrong");
        Mock<IAuthenticationService> authentication = new();
        authentication.Setup(service => service.LoginAsync(request, CancellationToken.None))
            .ThrowsAsync(new AuthenticationRejectedException());
        IdentityController controller = new(authentication.Object, Mock.Of<IOtpVerificationService>());

        ActionResult<OtpChallengeResponse> result = await controller.LoginAsync(request, CancellationToken.None);
        UnauthorizedObjectResult unauthorized = result.Result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        ProblemDetails details = unauthorized.Value.Should().BeOfType<ProblemDetails>().Subject;

        unauthorized.StatusCode.Should().Be(401);
        details.Title.Should().Be("Usuario no autorizado");
        details.Status.Should().Be(401);
    }

    [Fact]
    public async Task VerifyOtpAsync_ShouldReturnAccessTokenAfterSuccessfulVerification()
    {
        VerifyOtpRequest request = new(Guid.NewGuid(), "001234");
        AuthenticationResponse response = new("access-token");
        Mock<IOtpVerificationService> otp = new();
        otp.Setup(service => service.VerifyAsync(request, CancellationToken.None)).ReturnsAsync(response);
        IdentityController controller = new(Mock.Of<IAuthenticationService>(), otp.Object);

        ActionResult<AuthenticationResponse> result = await controller.VerifyOtpAsync(request, CancellationToken.None);

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().Be(response);
        otp.Verify(service => service.VerifyAsync(request, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task VerifyOtpAsync_ShouldReturnGenericUnauthorizedProblem()
    {
        VerifyOtpRequest request = new(Guid.NewGuid(), "000000");
        Mock<IOtpVerificationService> otp = new();
        otp.Setup(service => service.VerifyAsync(request, CancellationToken.None))
            .ThrowsAsync(new AuthenticationRejectedException());
        IdentityController controller = new(Mock.Of<IAuthenticationService>(), otp.Object);

        ActionResult<AuthenticationResponse> result = await controller.VerifyOtpAsync(request, CancellationToken.None);
        UnauthorizedObjectResult unauthorized = result.Result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        ProblemDetails details = unauthorized.Value.Should().BeOfType<ProblemDetails>().Subject;

        unauthorized.StatusCode.Should().Be(401);
        details.Title.Should().Be("Usuario no autorizado");
    }

    [Fact]
    public async Task ResendOtpAsync_ShouldMapValidationExceptionToBadRequest()
    {
        ResendOtpRequest request = new(Guid.Empty);
        Mock<IOtpVerificationService> otp = new();
        otp.Setup(service => service.ResendAsync(request, CancellationToken.None))
            .ThrowsAsync(new ValidationException([new ValidationFailure("ChallengeId", "ChallengeId is required.")]));
        IdentityController controller = new(Mock.Of<IAuthenticationService>(), otp.Object);

        ActionResult<OtpChallengeResponse> result = await controller.ResendOtpAsync(request, CancellationToken.None);
        BadRequestObjectResult badRequest = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        ValidationProblemDetails details = badRequest.Value.Should().BeOfType<ValidationProblemDetails>().Subject;

        badRequest.StatusCode.Should().Be(400);
        details.Errors.Should().ContainKey("ChallengeId");
    }
}