using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Application.Ports.Identity;

public interface IJwtTokenService
{
    string CreateAccessToken(
        Guid userId,
        Guid organizationId,
        UserRole role,
        AccountType accountType);
}