using Mycroft.Server.Application.Contracts.CoreTracking;

namespace Mycroft.Server.Application.Services.CoreTracking;

public interface ICommentService
{
    Task<CommentDto> CreateAsync(
        Guid taskId,
        CreateCommentRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CommentDto>> GetByTaskIdAsync(
        Guid taskId,
        CancellationToken cancellationToken = default);

    Task<CommentDto> UpdateAsync(
        Guid commentId,
        UpdateCommentRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid commentId, CancellationToken cancellationToken = default);
}