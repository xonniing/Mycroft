namespace Mycroft.Server.Application.Ports.Identity;

public interface IPasswordHasher
{
    string Hash(string password);
}