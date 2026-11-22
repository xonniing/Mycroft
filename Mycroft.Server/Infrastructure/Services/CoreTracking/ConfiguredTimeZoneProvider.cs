using Microsoft.Extensions.Options;
using Mycroft.Server.Application.Ports.CoreTracking;

namespace Mycroft.Server.Infrastructure.Services.CoreTracking;

internal sealed class ConfiguredTimeZoneProvider(IOptions<TimeTrackingOptions> options)
    : ITimeZoneProvider
{
    public string TimeZoneId { get; } = options.Value.TimeZoneId;

    public TimeZoneInfo TimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId);
}