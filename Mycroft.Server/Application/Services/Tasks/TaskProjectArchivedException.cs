namespace Mycroft.Server.Application.Services.Tasks;

public sealed class TaskProjectArchivedException()
    : Exception("Este proyecto está archivado y no admite modificaciones");