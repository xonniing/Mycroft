using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/time-entries")]
public sealed class TimeEntriesController(
    ITimeTrackingService timeTrackingService,
    IDailyTimeSummaryService dailyTimeSummaryService,
    IMonthlyTimeSummaryService monthlyTimeSummaryService) : ControllerBase
{
    /// <summary>
    /// Gets the server time zone and current UTC instant.
    /// </summary>
    [HttpGet("context")]
    [ProducesResponseType(typeof(TimeContextDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public ActionResult<TimeContextDto> GetTimeContext()
    {
        return Ok(timeTrackingService.GetTimeContext());
    }

    /// <summary>
    /// Gets eligible tasks for the authenticated user's organization.
    /// </summary>
    [HttpGet("eligible-tasks")]
    [ProducesResponseType(typeof(IReadOnlyList<TrackingTaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<TrackingTaskDto>>> GetEligibleTasksAsync(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<TrackingTaskDto> tasks = await timeTrackingService.GetEligibleTasksAsync(cancellationToken);
        return Ok(tasks);
    }

    /// <summary>
    /// Creates an immutable time entry for the authenticated user.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TimeEntryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TimeEntryDto>> CreateAsync(
        CreateTimeEntryRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            TimeEntryDto response = await timeTrackingService.CreateAsync(request, cancellationToken);
            return Created($"/api/v1/time-entries/{response.Id}", response);
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Eligible task not found",
                Detail = exception.Message
            });
        }
        catch (DomainRuleException)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Time entry conflict",
                Detail = "Conflicto de horario: Ya tienes una tarea en este rango"
            });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [exception.ParamName ?? "request"] = [exception.Message]
            }));
        }
    }

    /// <summary>
    /// Gets the authenticated user's daily summary for a local calendar date.
    /// </summary>
    [HttpGet("daily")]
    [ProducesResponseType(typeof(DailyTimeSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<DailyTimeSummaryDto>> GetDailySummaryAsync(
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        try
        {
            DailyTimeSummaryDto summary = await dailyTimeSummaryService.GetAsync(date, cancellationToken);
            return Ok(summary);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid local date",
                Detail = exception.Message
            });
        }
    }

    /// <summary>
    /// Gets the authenticated user's monthly summary for a local calendar month.
    /// </summary>
    [HttpGet("monthly")]
    [ProducesResponseType(typeof(IReadOnlyList<MonthlyTimeSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<MonthlyTimeSummaryDto>>> GetMonthlySummaryAsync(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyList<MonthlyTimeSummaryDto> summary = await monthlyTimeSummaryService.GetAsync(
                year,
                month,
                cancellationToken);
            return Ok(summary);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid local month",
                Detail = exception.Message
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