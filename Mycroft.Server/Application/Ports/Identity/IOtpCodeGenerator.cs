namespace Mycroft.Server.Application.Ports.Identity;

public interface IOtpCodeGenerator
{
    string GenerateCode();
}