namespace Mycroft.Server.Application.Contracts.Identity;

public sealed record LoginRequest(string Email, string Password);