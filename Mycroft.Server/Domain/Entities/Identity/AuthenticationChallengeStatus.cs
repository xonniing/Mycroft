namespace Mycroft.Server.Domain.Entities.Identity;

public enum AuthenticationChallengeStatus : byte
{
    PendingDelivery = 1,
    Active = 2,
    Consumed = 3,
    Invalidated = 4,
    Expired = 5,
    AttemptsExhausted = 6
}