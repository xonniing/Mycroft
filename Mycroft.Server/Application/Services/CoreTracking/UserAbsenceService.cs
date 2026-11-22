using FluentValidation;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.CoreTracking;

public sealed class UserAbsenceService(
    IUserAbsenceRepository userAbsenceRepository,
    ICurrentUser currentUser,
    IValidator<CreateUserAbsenceRequest> createValidator) : IUserAbsenceService
{
    /// <inheritdoc />
    public async Task<UserAbsenceDto> CreateAsync(
        CreateUserAbsenceRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        UserAbsence userAbsence = UserAbsence.Create(
            Guid.NewGuid(),
            currentUser.UserId,
            currentUser.OrganizationId,
            request.StartDate,
            request.EndDate,
            request.AbsenceType,
            DateTime.UtcNow);

        await userAbsenceRepository.AddAsync(userAbsence, cancellationToken);

        return new UserAbsenceDto(
            userAbsence.Id,
            userAbsence.StartDate,
            userAbsence.EndDate,
            userAbsence.AbsenceType,
            userAbsence.CreatedAt);
    }
}