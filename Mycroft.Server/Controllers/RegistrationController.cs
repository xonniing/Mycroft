using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/identity")]
public sealed class RegistrationController(IRegistrationService registrationService) : ControllerBase
{
    /// <summary>
    /// Registers an active personal account without issuing an access token.
    /// </summary>
    /// <param name="request">The full name, email and password for the new account.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>No content after the account and personal workspace have been persisted.</returns>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await registrationService.RegisterAsync(request, cancellationToken);
            return NoContent();
        }
        catch (RegistrationRejectedException)
        {
            return NoContent();
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception))
            {
                Status = StatusCodes.Status400BadRequest
            });
        }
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