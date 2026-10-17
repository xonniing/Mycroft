namespace Mycroft.Server.Application.Contracts.Identity;

public sealed record ResendOtpRequest(Guid ChallengeId);