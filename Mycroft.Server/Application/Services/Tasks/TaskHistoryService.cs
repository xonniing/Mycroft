using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskHistoryService(
    ITaskHistoryReadRepository taskHistoryReadRepository,
    ICurrentUser currentUser) : ITaskHistoryService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<TaskHistoryEventResponse>> GetTaskHistoryAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        return taskHistoryReadRepository.GetTaskHistoryAsync(
            taskId,
            currentUser.OrganizationId,
            cancellationToken);
    }
}