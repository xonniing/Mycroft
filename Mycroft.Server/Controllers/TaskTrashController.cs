using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Tasks;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class TaskTrashController(ITaskTrashService taskTrashService) : ControllerBase
{
    /// <summary>
    /// Gets the restorable tasks in the authenticated organization.
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The restorable task items.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(TaskTrashListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetRestorableTasksAsync(CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyList<TrashTaskResponse> items = await taskTrashService.GetRestorableTasksAsync(cancellationToken);
            return Ok(new TaskTrashListResponse(items));
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
    }

    /// <summary>
    /// Soft-deletes a task when permitted by the application service.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>No content when the task has been deleted or was already deleted.</returns>
    [HttpDelete("{taskId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAsync(Guid taskId, CancellationToken cancellationToken)
    {
        try
        {
            await taskTrashService.DeleteAsync(new TrashTaskRequest(taskId), cancellationToken);
            return NoContent();
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
        catch (UnauthorizedAccessException)
        {
            return Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Task access denied",
                detail: "You are not allowed to delete this task.");
        }
        catch (KeyNotFoundException)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Task not found",
                detail: "The task was not found in this organization.");
        }
    }

    /// <summary>
    /// Restores a task when permitted by the application service.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>No content when the task has been restored.</returns>
    [HttpPost("{taskId:guid}/restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RestoreAsync(Guid taskId, CancellationToken cancellationToken)
    {
        try
        {
            await taskTrashService.RestoreAsync(new TrashTaskRequest(taskId), cancellationToken);
            return NoContent();
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
        catch (UnauthorizedAccessException)
        {
            return Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Task access denied",
                detail: "You are not allowed to restore this task.");
        }
        catch (KeyNotFoundException)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Task not found",
                detail: "The task was not found in this organization.");
        }
        catch (TaskRestorationConflictException)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Task cannot be restored",
                detail: "The task cannot be restored in its current state.");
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