using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Services.CoreTracking;

public interface IUserAbsenceService
{
    /// <summary>
    /// Creates an inclusive absence range for the authenticated user.
    /// </summary>
    Task<UserAbsenceDto> CreateAsync(
        CreateUserAbsenceRequest request,
        CancellationToken cancellationToken = default);
}