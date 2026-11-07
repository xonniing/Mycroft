namespace Mycroft.Server.Application.Ports;

public interface IAttachmentStorage
{
    Task SaveAsync(string guidName, ReadOnlyMemory<byte> content, CancellationToken cancellationToken = default);

    Task DeleteAsync(string guidName, CancellationToken cancellationToken = default);
}