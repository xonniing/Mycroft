namespace Mycroft.Server.Application.Ports.Identity;

public interface IPasswordVerifier
{
    bool Verify(string password, string passwordHash);
}