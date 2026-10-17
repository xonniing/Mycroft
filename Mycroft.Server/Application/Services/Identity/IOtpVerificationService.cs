using Mycroft.Server.Application.Contracts.Identity;

namespace Mycroft.Server.Application.Services.Identity;

public interface IOtpVerificationService
{
    Task<AuthenticationResponse> VerifyAsync(
        VerifyOtpRequest request,
        CancellationToken cancellationToken = default);

    Task<OtpChallengeResponse> ResendAsync(
        ResendOtpRequest request,
        CancellationToken cancellationToken = default);
}