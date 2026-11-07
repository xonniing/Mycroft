namespace Mycroft.Server.Application.Ports;

public interface IAttachmentContentInspector
{
    Task<AttachmentContentInspection> InspectAsync(
        Stream content,
        CancellationToken cancellationToken = default);
}

public sealed record AttachmentContentInspection(byte[] Content, string MimeType);