namespace Mycroft.Server.Application.Ports.CoreTracking;

public interface ITimeZoneProvider
{
    string TimeZoneId { get; }
    TimeZoneInfo TimeZone { get; }
}