namespace Mycroft.Server.Application.Contracts.Identity;

public sealed record VerifyOtpRequest(Guid ChallengeId, string Code);