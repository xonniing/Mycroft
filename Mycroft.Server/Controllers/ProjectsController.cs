using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Tasks;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class ProjectsController(ITaskService taskService) : ControllerBase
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
        IReadOnlyList<ProjectDto> projects = await taskService.GetProjectsAsync(cancellationToken);
        return Ok(projects);
    }
}