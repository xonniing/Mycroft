namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed record TaskDueDateUpdateContext(
    Guid? AssigneeId,
    DateTime? DueDate,
    DateTime? UpdatedAt);