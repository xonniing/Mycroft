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
    /// <returns>No content after creation, or a conflict problem when the email is already registered.</returns>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            RegistrationResult result = await registrationService.RegisterAsync(request, cancellationToken);
            return result switch
            {
                RegistrationResult.Created => NoContent(),
                RegistrationResult.EmailAlreadyRegistered => EmailAlreadyRegisteredProblem(),
                _ => throw new InvalidOperationException("The registration result is not supported.")
            };
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception))
            {
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    private ObjectResult EmailAlreadyRegisteredProblem()
    {
        ProblemDetails problemDetails = new()
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Registration conflict"
        };
        problemDetails.Extensions["code"] = "email_already_registered";

        return new ObjectResult(problemDetails)
        {
            StatusCode = StatusCodes.Status409Conflict,
            ContentTypes = { "application/problem+json" }
        };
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