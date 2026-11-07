using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/profile")]
public sealed class OwnProfileController(IOwnProfileService ownProfileService) : ControllerBase
{
    /// <summary>
    /// Retrieves the authenticated user's profile.
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The authenticated user's full name and email.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(OwnProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<OwnProfileResponse>> GetOwnProfileAsync(
        CancellationToken cancellationToken)
    {
        OwnProfileResponse profile = await ownProfileService.GetOwnProfileAsync(cancellationToken);
        return Ok(profile);
    }

    /// <summary>
    /// Updates the authenticated user's full name.
    /// </summary>
    /// <param name="request">The full name to save.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The updated authenticated user's profile.</returns>
    [HttpPatch]
    [ProducesResponseType(typeof(OwnProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<OwnProfileResponse>> UpdateOwnProfileAsync(
        UpdateOwnProfileRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            OwnProfileResponse profile = await ownProfileService.UpdateOwnProfileAsync(
                request,
                cancellationToken);
            return Ok(profile);
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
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