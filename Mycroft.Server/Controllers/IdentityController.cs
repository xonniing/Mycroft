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
    IAuthenticationService authenticationService) : ControllerBase
{
    private const string UNAUTHORIZED_MESSAGE = "Usuario no autorizado";

    /// <summary>
    /// Authenticates the supplied credentials and returns an access token.
    /// </summary>
    /// <param name="request">The user's email and password.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The access token issued by the authentication service.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthenticationResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            AuthenticationResponse response = await authenticationService.AuthenticateAsync(request, cancellationToken);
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