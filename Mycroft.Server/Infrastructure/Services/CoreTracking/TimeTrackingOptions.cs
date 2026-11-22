namespace Mycroft.Server.Infrastructure.Services.CoreTracking;

public sealed class TimeTrackingOptions
{
    public const string SectionName = "TimeTracking";

    public string TimeZoneId { get; set; } = string.Empty;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(TimeZoneId))
        {
            throw new InvalidOperationException("TimeTracking:TimeZoneId must be configured.");
        }

        _ = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
    }
}