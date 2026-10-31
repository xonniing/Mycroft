namespace Mycroft.Server.Application.Contracts.Identity;

public sealed record RegisterRequest(string FullName, string Email, string Password);