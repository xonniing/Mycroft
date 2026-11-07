using FluentValidation;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.Identity;

public sealed class OwnProfileService(
    IOwnProfileRepository ownProfileRepository,
    IOwnProfileReadRepository ownProfileReadRepository,
    ICurrentUser currentUser,
    IValidator<UpdateOwnProfileRequest> updateRequestValidator) : IOwnProfileService
{
    public async Task<OwnProfileResponse> GetOwnProfileAsync(CancellationToken cancellationToken = default)
    {
        OwnProfileResponse? profile = await ownProfileReadRepository.GetByIdAsync(
            currentUser.UserId,
            currentUser.OrganizationId,
            cancellationToken);

        return profile ?? throw new InvalidOperationException("The authenticated user's profile was not found.");
    }

    public async Task<OwnProfileResponse> UpdateOwnProfileAsync(
        UpdateOwnProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        await updateRequestValidator.ValidateAndThrowAsync(request, cancellationToken);

        bool updated = await ownProfileRepository.UpdateFullNameAsync(
            currentUser.UserId,
            currentUser.OrganizationId,
            request.FullName,
            cancellationToken);

        if (!updated)
        {
            throw new InvalidOperationException("The authenticated user's profile was not found.");
        }

        return await GetOwnProfileAsync(cancellationToken);
    }
}