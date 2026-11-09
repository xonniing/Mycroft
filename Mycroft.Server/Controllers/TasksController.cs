using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Tasks;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class TasksController(
    ITaskService taskService,
    ITaskStatusService taskStatusService,
    ITaskHistoryService taskHistoryService) : ControllerBase
{
    /// <summary>
    /// Gets a filtered and paginated task list for the authenticated organization.
    /// </summary>
    /// <param name="request">The approved task filters and page settings.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The requested task page.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(TaskListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TaskListResponse>> GetTasksAsync(
        [FromQuery] TaskFilterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            TaskListResponse response = await taskService.GetTasksAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
    }

    /// <summary>
    /// Gets the history events for a task in the authenticated organization.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The task history events.</returns>
    [HttpGet("{id:guid}/history")]
    [ProducesResponseType(typeof(IReadOnlyList<TaskHistoryEventResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<TaskHistoryEventResponse>>> GetTaskHistoryAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<TaskHistoryEventResponse> response = await taskHistoryService.GetTaskHistoryAsync(
            id,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Changes the status of a task in the authenticated organization.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="request">The requested status and optional comment.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>No content when the status change succeeds.</returns>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeTaskStatusAsync(
        Guid id,
        ChangeTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await taskStatusService.ChangeStatusAsync(id, request, cancellationToken);
            return NoContent();
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (TaskStatusConflictException)
        {
            return Conflict();
        }
    }

    /// <summary>
    /// Creates a task in the authenticated organization, assigned to the current user.
    /// </summary>
    /// <param name="request">The task fields supplied by the client.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The identifier of the created task.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateTaskAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            Guid taskId = await taskService.CreateTaskAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { id = taskId });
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
                Title = "Project not found",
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