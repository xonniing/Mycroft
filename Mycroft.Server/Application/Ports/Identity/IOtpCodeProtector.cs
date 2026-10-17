namespace Mycroft.Server.Application.Ports.Identity;

public interface IOtpCodeProtector
{
    string ComputeDigest(string code);

    bool Verify(string code, string digest);
}