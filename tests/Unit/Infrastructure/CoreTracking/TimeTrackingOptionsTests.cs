using FluentAssertions;
using Mycroft.Server.Infrastructure.Services.CoreTracking;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.CoreTracking;

public sealed class TimeTrackingOptionsTests
{
    [Fact]
    public void Validate_ShouldAcceptConfiguredTimeZone()
    {
        TimeTrackingOptions options = new() { TimeZoneId = "UTC" };

        Action act = options.Validate;

        act.Should().NotThrow();
    }

    [Fact]
    public void Validate_ShouldRejectMissingTimeZone()
    {
        TimeTrackingOptions options = new();

        Action act = options.Validate;

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("TimeTracking:TimeZoneId must be configured.");
    }

    [Fact]
    public void Validate_ShouldRejectUnknownTimeZone()
    {
        TimeTrackingOptions options = new() { TimeZoneId = "Unknown/TimeZone" };

        Action act = options.Validate;

        act.Should().Throw<TimeZoneNotFoundException>();
    }
}