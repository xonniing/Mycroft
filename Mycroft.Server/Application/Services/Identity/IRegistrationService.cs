using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Services.Identity;

public interface IRegistrationService
{
    /// <summary>
    /// Creates an active personal account and its isolated workspace.
    /// </summary>
    Task<RegistrationResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
}