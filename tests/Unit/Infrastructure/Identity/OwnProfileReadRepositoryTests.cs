using Dapper;
using FluentAssertions;
using Mycroft.Server.Infrastructure.Repositories.Identity;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Identity;

public sealed class OwnProfileReadRepositoryTests
{
    [Fact]
    public void BuildGetByIdCommand_ShouldParameterizeBothIdentityScopesAndExcludeSensitiveColumns()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();
        CancellationToken cancellationToken = new CancellationTokenSource().Token;

        CommandDefinition command = OwnProfileReadRepository.BuildGetByIdCommand(
            userId,
            organizationId,
            cancellationToken);

        command.CommandText.Should().Contain("SELECT FullName, Email");
        command.CommandText.Should().Contain("Id = @UserId");
        command.CommandText.Should().Contain("OrganizationId = @OrganizationId");
        command.CommandText.Should().Contain("IsDeleted = 0");
        command.CommandText.Should().NotContain("PasswordHash");
        command.CommandText.Should().NotContain("SELECT *");
        command.Parameters.Should().BeEquivalentTo(new { UserId = userId, OrganizationId = organizationId });
        command.CancellationToken.Should().Be(cancellationToken);
    }
}