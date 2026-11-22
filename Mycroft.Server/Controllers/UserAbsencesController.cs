using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/user-absences")]
public sealed class UserAbsencesController(IUserAbsenceService userAbsenceService) : ControllerBase
{
    /// <summary>
    /// Creates an inclusive absence range for the authenticated user.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(UserAbsenceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserAbsenceDto>> CreateAsync(
        CreateUserAbsenceRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            UserAbsenceDto response = await userAbsenceService.CreateAsync(request, cancellationToken);
            return Created($"/api/v1/user-absences/{response.Id}", response);
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(exception.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray())));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [exception.ParamName ?? "request"] = [exception.Message]
            }));
        }
        catch (DomainRuleException)
        {
            return BadRequest();
        }
    }
}