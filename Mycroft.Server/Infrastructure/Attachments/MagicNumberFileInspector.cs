using System.Buffers;
using Mycroft.Server.Application.Ports;

namespace Mycroft.Server.Infrastructure.Attachments;

internal sealed class MagicNumberFileInspector : IAttachmentContentInspector
{
    private const int MAXIMUM_FILE_SIZE_BYTES = 10_485_760;
    private const int BUFFER_SIZE_BYTES = 81_920;
    private static readonly byte[] _pdfSignature = "%PDF-"u8.ToArray();
    private static readonly byte[] _pngSignature = [137, 80, 78, 71, 13, 10, 26, 10];

    public async Task<AttachmentContentInspection> InspectAsync(
        Stream content,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        using MemoryStream buffer = new();
        byte[] rentedBuffer = ArrayPool<byte>.Shared.Rent(BUFFER_SIZE_BYTES);

        try
        {
            int totalBytes = 0;
            int bytesRead;
            while ((bytesRead = await content.ReadAsync(
                       rentedBuffer.AsMemory(0, BUFFER_SIZE_BYTES),
                       cancellationToken)) > 0)
            {
                totalBytes += bytesRead;
                if (totalBytes > MAXIMUM_FILE_SIZE_BYTES)
                {
                    throw new InvalidDataException("The attachment exceeds the maximum file size.");
                }

                await buffer.WriteAsync(
                    rentedBuffer.AsMemory(0, bytesRead),
                    cancellationToken);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rentedBuffer);
        }

        byte[] bytes = buffer.ToArray();
        string mimeType = GetMimeType(bytes);
        return new AttachmentContentInspection(bytes, mimeType);
    }

    private static string GetMimeType(ReadOnlySpan<byte> content)
    {
        if (content.StartsWith(_pdfSignature))
        {
            return "application/pdf";
        }

        if (content.StartsWith(_pngSignature))
        {
            return "image/png";
        }

        if (content.Length >= 3 && content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF)
        {
            return "image/jpeg";
        }

        throw new InvalidDataException("The attachment must contain PDF, PNG, or JPEG data.");
    }
}