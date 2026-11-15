using System.Text.Json.Serialization;

namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed class RescheduleTaskDueDateRequest
{
    public DateTime DueDate { get; init; }

    [JsonRequired]
    public DateTime? ExpectedUpdatedAt { get; init; }
}