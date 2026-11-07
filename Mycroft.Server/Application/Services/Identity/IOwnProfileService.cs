using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Services.Identity;

public interface IOwnProfileService
{
    /// <summary>
    /// Retrieves the authenticated user's profile.
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The authenticated user's profile.</returns>
    Task<OwnProfileResponse> GetOwnProfileAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the authenticated user's full name and returns the saved profile.
    /// </summary>
    /// <param name="request">The profile fields to update.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The updated authenticated user's profile.</returns>
    Task<OwnProfileResponse> UpdateOwnProfileAsync(
        UpdateOwnProfileRequest request,
        CancellationToken cancellationToken = default);
}