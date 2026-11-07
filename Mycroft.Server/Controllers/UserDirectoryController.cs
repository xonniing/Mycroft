using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/users/directory")]
public sealed class UserDirectoryController(IUserDirectoryService userDirectoryService) : ControllerBase
{
    /// <summary>
    /// Busca personas por nombre completo dentro de la organización autenticada.
    /// </summary>
    /// <param name="request">El texto y la página solicitados.</param>
    /// <param name="cancellationToken">El token de cancelación de la solicitud.</param>
    /// <returns>Una página de personas con identificador y nombre completo.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(UserDirectorySearchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDirectorySearchResponse>> SearchAsync(
        [FromQuery] UserDirectorySearchRequest request,
        CancellationToken cancellationToken)
    {
        UserDirectorySearchResponse response = await userDirectoryService.SearchAsync(
            request,
            cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Resuelve una persona del directorio dentro de la organización autenticada.
    /// </summary>
    /// <param name="userId">El identificador de la persona.</param>
    /// <param name="cancellationToken">El token de cancelación de la solicitud.</param>
    /// <returns>La persona si existe en la organización; de lo contrario, 404.</returns>
    [HttpGet("{userId:guid}")]
    [ProducesResponseType(typeof(UserDirectoryItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDirectoryItemResponse>> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        UserDirectoryItemResponse? response = await userDirectoryService.GetByIdAsync(
            userId,
            cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }
}