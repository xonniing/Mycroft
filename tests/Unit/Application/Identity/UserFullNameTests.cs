using FluentAssertions;
using Mycroft.Server.Domain.Entities.Identity;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Identity;

public sealed class UserFullNameTests
{
    [Fact]
    public void ChangeFullName_ShouldUpdateOnlyFullNameWithinTheAllowedLimit()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        User user = new(userId, "ada@example.com", "hash", "Ada", organizationId);
        string fullName = new('A', 150);

        user.ChangeFullName(fullName);

        user.FullName.Should().Be(fullName);
        user.Id.Should().Be(userId);
        user.Email.Should().Be("ada@example.com");
        user.PasswordHash.Should().Be("hash");
        user.OrganizationId.Should().Be(organizationId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangeFullName_ShouldRejectBlankValuesWithoutChangingTheUser(string fullName)
    {
        User user = new(Guid.NewGuid(), "ada@example.com", "hash", "Ada", Guid.NewGuid());

        Action change = () => user.ChangeFullName(fullName);

        change.Should().Throw<ArgumentException>();
        user.FullName.Should().Be("Ada");
    }

    [Fact]
    public void ChangeFullName_ShouldRejectValuesAboveTheAllowedLimit()
    {
        User user = new(Guid.NewGuid(), "ada@example.com", "hash", "Ada", Guid.NewGuid());

        Action change = () => user.ChangeFullName(new string('A', 151));

        change.Should().Throw<ArgumentException>();
        user.FullName.Should().Be("Ada");
    }
}