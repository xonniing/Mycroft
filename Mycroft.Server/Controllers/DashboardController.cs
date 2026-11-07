using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Dashboard;
using Mycroft.Server.Application.Services.Dashboard;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    /// <summary>
    /// Gets the pending and blocked task counts for the authenticated organization.
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The current dashboard summary.</returns>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(DashboardSummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<DashboardSummaryResponse>> GetStatsAsync(
        CancellationToken cancellationToken)
    {
        DashboardSummaryResponse response = await dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Gets the five most recent activity events for the authenticated organization.
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>Recent activity, or an empty list when no events exist.</returns>
    [HttpGet("activity")]
    [ProducesResponseType(typeof(IReadOnlyList<ActivityItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<ActivityItemResponse>>> GetActivityAsync(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ActivityItemResponse> activity = await dashboardService.GetActivityAsync(
            cancellationToken);
        return Ok(activity);
    }
}