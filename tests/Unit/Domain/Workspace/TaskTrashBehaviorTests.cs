using FluentAssertions;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Xunit;

namespace Mycroft.Server.UnitTests.Domain.Workspace;

public sealed class TaskTrashBehaviorTests
{
    [Fact]
    public void MarkAsDeleted_ShouldSetDeletionStateAndPreserveTask()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTask();

        task.MarkAsDeleted();

        task.IsDeleted.Should().BeTrue();
        task.DeletedAt.Should().NotBeNull();
        task.DeletedAt!.Value.Kind.Should().Be(DateTimeKind.Utc);
        task.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void MarkAsDeleted_ShouldPreserveOriginalDeletionTimeWhenCalledAgain()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTask();
        task.MarkAsDeleted();
        DateTime deletedAt = task.DeletedAt!.Value;

        task.MarkAsDeleted();

        task.IsDeleted.Should().BeTrue();
        task.DeletedAt.Should().Be(deletedAt);
    }

    [Fact]
    public void Restore_ShouldAllowCreatorAtExactlyThirtyDays()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTask();
        task.MarkAsDeleted();
        DateTime restoreTime = task.DeletedAt!.Value.AddDays(30);

        task.Restore(task.CreatedById, restoreTime);

        task.IsDeleted.Should().BeFalse();
        task.DeletedAt.Should().BeNull();
    }

    [Fact]
    public void Restore_ShouldRejectActorOtherThanCreatorWithoutChangingDeletionState()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTask();
        task.MarkAsDeleted();
        DateTime deletedAt = task.DeletedAt!.Value;

        Action restore = () => task.Restore(Guid.NewGuid(), deletedAt.AddDays(1));

        restore.Should().Throw<DomainRuleException>();
        task.IsDeleted.Should().BeTrue();
        task.DeletedAt.Should().Be(deletedAt);
    }

    [Fact]
    public void Restore_ShouldRejectExpiredTaskWithoutChangingDeletionState()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTask();
        task.MarkAsDeleted();
        DateTime deletedAt = task.DeletedAt!.Value;

        Action restore = () => task.Restore(task.CreatedById, deletedAt.AddDays(30).AddTicks(1));

        restore.Should().Throw<DomainRuleException>();
        task.IsDeleted.Should().BeTrue();
        task.DeletedAt.Should().Be(deletedAt);
    }

    private static Mycroft.Server.Domain.Entities.Workspace.Task CreateTask()
    {
        return new Mycroft.Server.Domain.Entities.Workspace.Task
        {
            Id = Guid.NewGuid(),
            CreatedById = Guid.NewGuid()
        };
    }
}