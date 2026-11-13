using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Mycroft.Server.Application.Contracts.Projects;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Projects;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class ProjectsController(IProjectManagementService projectManagementService) : ControllerBase
{
    /// <summary>
    /// Gets non-deleted projects for the authenticated organization.
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The organization's projects, or an empty list.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<ProjectDto>>> GetProjectsAsync(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ProjectDto> projects = await projectManagementService.GetProjectsAsync(cancellationToken);
        return Ok(projects);
    }

    /// <summary>
    /// Creates a project in the authenticated organization.
    /// </summary>
    /// <param name="request">The project name supplied by the user.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The generated project identifier.</returns>
    [HttpPost]
    [Authorize(Roles = "2,3")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateProjectAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            Guid projectId = await projectManagementService.CreateAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { id = projectId });
        }
        catch (ValidationException exception)
        {
            return BadRequest(new ValidationProblemDetails(ToValidationErrors(exception)));
        }
    }

    /// <summary>
    /// Renames a project in the authenticated organization.
    /// </summary>
    /// <param name="id">The project identifier.</param>
    /// <param name="request">The new project name.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>No content when the project is renamed.</returns>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "2,3")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProjectAsync(
        Guid id,
        UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await projectManagementService.UpdateNameAsync(id, request, cancellationToken);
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
    }

    /// <summary>
    /// Soft-deletes a project in the authenticated organization.
    /// </summary>
    /// <param name="id">The project identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>No content when the project is marked deleted.</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "2,3")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProjectAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await projectManagementService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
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