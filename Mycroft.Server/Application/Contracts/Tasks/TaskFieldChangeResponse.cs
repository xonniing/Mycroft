namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed record TaskFieldChangeResponse(
    string Field,
    object? PreviousValue,
    object? NewValue);