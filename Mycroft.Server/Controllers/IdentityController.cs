using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/identity")]
public sealed class IdentityController(
    IAuthenticationService authenticationService,
    IOtpVerificationService otpVerificationService) : ControllerBase
{
    private const string UNAUTHORIZED_MESSAGE = "Usuario no autorizado";

    /// <summary>
    /// Validates credentials and starts the email OTP challenge.
    /// </summary>
    /// <param name="request">The user's email and password.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The OTP challenge reference, without an access token.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(OtpChallengeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OtpChallengeResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            OtpChallengeResponse response = await authenticationService.LoginAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (AuthenticationRejectedException)
        {
            return UnauthorizedProblem();
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
    }

    /// <summary>
    /// Verifies the OTP and returns an access token after successful consumption.
    /// </summary>
    /// <param name="request">The challenge reference and OTP code.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The authenticated access token.</returns>
    [HttpPost("otp/verify")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthenticationResponse>> VerifyOtpAsync(
        VerifyOtpRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            AuthenticationResponse response = await otpVerificationService.VerifyAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (AuthenticationRejectedException)
        {
            return UnauthorizedProblem();
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
    }

    /// <summary>
    /// Resends the OTP for an eligible challenge.
    /// </summary>
    /// <param name="request">The challenge reference.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The replacement OTP challenge reference.</returns>
    [HttpPost("otp/resend")]
    [ProducesResponseType(typeof(OtpChallengeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OtpChallengeResponse>> ResendOtpAsync(
        ResendOtpRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            OtpChallengeResponse response = await otpVerificationService.ResendAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (AuthenticationRejectedException)
        {
            return UnauthorizedProblem();
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
    }

    private UnauthorizedObjectResult UnauthorizedProblem()
    {
        return Unauthorized(new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = UNAUTHORIZED_MESSAGE
        });
    }

    private static Dictionary<string, string[]> ToValidationErrors(ValidationException exception)
    {
        return exception.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());
    }
}