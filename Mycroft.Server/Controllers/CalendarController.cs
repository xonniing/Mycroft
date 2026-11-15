using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Calendar;
using Mycroft.Server.Application.Services.Calendar;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/calendar")]
public sealed class CalendarController(ICalendarService calendarService) : ControllerBase
{
    /// <summary>
    /// Gets the authenticated user's calendar tasks for a date interval.
    /// </summary>
    /// <param name="request">The visible interval and optional task filters.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The calendar tasks matching the request.</returns>
    [HttpGet("tasks")]
    [ProducesResponseType(typeof(IReadOnlyList<CalendarTaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CalendarTaskResponse>>> GetTasksAsync(
        [FromQuery] CalendarTasksRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyList<CalendarTaskResponse> response = await calendarService.GetTasksAsync(
                request,
                cancellationToken);

            return Ok(response);
        }
        catch (ValidationException exception)
        {
            Dictionary<string, string[]> errors = exception.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return BadRequest(new ValidationProblemDetails(errors));
        }
    }
}