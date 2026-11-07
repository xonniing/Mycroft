namespace Mycroft.Server.Infrastructure.Attachments;

internal sealed class AttachmentStorageOptions
{
    public const string SectionName = "AttachmentStorage";

    public string DirectoryPath { get; set; } = string.Empty;
}