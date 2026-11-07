using Microsoft.Extensions.Options;
using Mycroft.Server.Application.Ports;

namespace Mycroft.Server.Infrastructure.Attachments;

internal sealed class VolumeAttachmentStorage(IOptions<AttachmentStorageOptions> options)
    : IAttachmentStorage
{
    private readonly string _directoryPath = Path.GetFullPath(options.Value.DirectoryPath);

    public async Task SaveAsync(
        string guidName,
        ReadOnlyMemory<byte> content,
        CancellationToken cancellationToken = default)
    {
        string filePath = GetFilePath(guidName);
        Directory.CreateDirectory(_directoryPath);

        await using FileStream fileStream = new(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81_920,
            useAsync: true);

        await fileStream.WriteAsync(content, cancellationToken);
    }

    public Task DeleteAsync(string guidName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        File.Delete(GetFilePath(guidName));
        return Task.CompletedTask;
    }

    private string GetFilePath(string guidName)
    {
        if (!Guid.TryParseExact(guidName, "N", out _))
        {
            throw new ArgumentException("The attachment identifier is invalid.", nameof(guidName));
        }

        return Path.Combine(_directoryPath, guidName);
    }
}