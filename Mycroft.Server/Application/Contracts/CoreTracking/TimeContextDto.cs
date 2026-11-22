namespace Mycroft.Server.Application.Contracts.CoreTracking;

public sealed record TimeContextDto(string TimeZoneId, DateTime ServerNowUtc);