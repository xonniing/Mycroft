using Mycroft.Server.Application.Ports.Identity;

namespace Mycroft.Server.Infrastructure.Security;

internal sealed class BcryptPasswordHasher : IPasswordHasher
{
    private const int MINIMUM_WORK_FACTOR = 12;

    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: MINIMUM_WORK_FACTOR);
    }
}