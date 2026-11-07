using Dapper;
using FluentAssertions;
using Mycroft.Server.Infrastructure.Repositories.Identity;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Identity;

public sealed class UserDirectoryReadRepositoryTests
{
    [Fact]
    public void BuildSearchCommand_ShouldScopeByOrganizationAndDeletedFlagAndReturnMinimalStablePages()
    {
        Guid organizationId = Guid.NewGuid();
        CancellationToken cancellationToken = new CancellationTokenSource().Token;

        CommandDefinition command = UserDirectoryReadRepository.BuildSearchCommand(
            " Ada ",
            2,
            20,
            organizationId,
            cancellationToken);
        DynamicParameters parameters = (DynamicParameters)command.Parameters!;

        command.CommandText.Should().Contain("OrganizationId = @OrganizationId");
        command.CommandText.Should().Contain("IsDeleted = 0");
        command.CommandText.Should().Contain("SELECT Id, FullName");
        command.CommandText.Should().Contain("Latin1_General_100_CI_AS");
        command.CommandText.Should().Contain("ORDER BY FullName");
        command.CommandText.Should().Contain("Id ASC");
        command.CommandText.Should().Contain("OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY");
        command.CommandText.Should().NotContain("SELECT *");
        command.CommandText.Should().NotContain("Email");
        parameters.Get<Guid>("OrganizationId").Should().Be(organizationId);
        parameters.Get<string>("Search").Should().Be("%Ada%");
        parameters.Get<long>("Offset").Should().Be(20);
        parameters.Get<int>("PageSize").Should().Be(20);
        command.CancellationToken.Should().Be(cancellationToken);
    }

    [Fact]
    public void BuildSearchCommand_ShouldEscapeWildcardsAndEnforcePageBounds()
    {
        CommandDefinition command = UserDirectoryReadRepository.BuildSearchCommand(
            "A%_ [B]",
            0,
            200,
            Guid.NewGuid());
        DynamicParameters parameters = (DynamicParameters)command.Parameters!;

        parameters.Get<string>("Search").Should().Be("%A\\%\\_ \\[B]%");
        parameters.Get<long>("Offset").Should().Be(0);
        parameters.Get<int>("PageSize").Should().Be(20);
    }

    [Fact]
    public void BuildGetByIdCommand_ShouldScopeTheMinimalProjectionByIdOrganizationAndDeletedFlag()
    {
        Guid userId = Guid.NewGuid();
        Guid organizationId = Guid.NewGuid();

        CommandDefinition command = UserDirectoryReadRepository.BuildGetByIdCommand(userId, organizationId);
        DynamicParameters parameters = (DynamicParameters)command.Parameters!;

        command.CommandText.Should().Contain("SELECT Id, FullName");
        command.CommandText.Should().Contain("Id = @UserId");
        command.CommandText.Should().Contain("OrganizationId = @OrganizationId");
        command.CommandText.Should().Contain("IsDeleted = 0");
        command.CommandText.Should().NotContain("SELECT *");
        command.CommandText.Should().NotContain("Email");
        parameters.Get<Guid>("UserId").Should().Be(userId);
        parameters.Get<Guid>("OrganizationId").Should().Be(organizationId);
    }
}