using Dapper;
using FluentAssertions;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Infrastructure.Repositories.Workspace;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Workspace;

public sealed class TaskTrashReadRepositoryTests
{
    [Fact]
    public void BuildGetRestorableTasksCommand_ShouldUseInclusiveUtcWindowAndExplicitTenant()
    {
        Guid organizationId = Guid.NewGuid();
        DateTime currentUtcTime = new(2026, 11, 8, 12, 0, 0, DateTimeKind.Utc);
        CancellationToken cancellationToken = new CancellationTokenSource().Token;

        CommandDefinition command = TaskTrashReadRepository.BuildGetRestorableTasksCommand(
            organizationId,
            currentUtcTime,
            cancellationToken);
        DynamicParameters parameters = (DynamicParameters)command.Parameters!;

        command.CommandText.Should().Contain("t.OrganizationId = @OrganizationId");
        command.CommandText.Should().Contain("t.IsDeleted = 1");
        command.CommandText.Should().Contain("t.DeletedAt >= @MinimumDeletedAt");
        command.CommandText.Should().NotContain("ProjectId");
        command.CommandText.Should().Contain("SELECT t.Id, t.Title, t.DeletedAt");
        parameters.Get<Guid>("OrganizationId").Should().Be(organizationId);
        parameters.Get<DateTime>("MinimumDeletedAt").Should().Be(currentUtcTime.AddDays(-30));
        command.CancellationToken.Should().Be(cancellationToken);
    }

    [Fact]
    public void NormalizeDeletedAtToUtc_ShouldPreserveTimestampAndSetUtcKind()
    {
        DateTime deletedAt = new(2026, 11, 8, 12, 0, 0, DateTimeKind.Unspecified);
        TrashTaskResponse task = new(Guid.NewGuid(), "Task", deletedAt);

        TrashTaskResponse normalizedTask = TaskTrashReadRepository.NormalizeDeletedAtToUtc(task);

        normalizedTask.DeletedAt.Should().Be(deletedAt);
        normalizedTask.DeletedAt.Kind.Should().Be(DateTimeKind.Utc);
    }
}