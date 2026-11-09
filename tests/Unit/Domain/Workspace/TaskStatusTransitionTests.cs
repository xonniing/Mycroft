using FluentAssertions;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using TaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using Xunit;

namespace Mycroft.Server.UnitTests.Domain.Workspace;

public sealed class TaskStatusTransitionTests
{
    [Theory]
    [InlineData(TaskStatus.ToDo, TaskStatus.InProgress)]
    [InlineData(TaskStatus.InProgress, TaskStatus.ToDo)]
    [InlineData(TaskStatus.InProgress, TaskStatus.InReview)]
    [InlineData(TaskStatus.InReview, TaskStatus.InProgress)]
    [InlineData(TaskStatus.InReview, TaskStatus.Done)]
    [InlineData(TaskStatus.Blocked, TaskStatus.ToDo)]
    [InlineData(TaskStatus.Blocked, TaskStatus.InProgress)]
    public void TransitionTo_ShouldApplyAllowedTransitions(TaskStatus initialStatus, TaskStatus newStatus)
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTaskInStatus(initialStatus);

        task.TransitionTo(newStatus);

        task.Status.Should().Be(newStatus);
    }

    [Theory]
    [InlineData(TaskStatus.ToDo)]
    [InlineData(TaskStatus.InProgress)]
    [InlineData(TaskStatus.InReview)]
    public void TransitionTo_ShouldAllowBlockingFromEveryOtherNonFinalStatus(TaskStatus initialStatus)
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTaskInStatus(initialStatus);

        task.TransitionTo(TaskStatus.Blocked, "Waiting for a dependency");

        task.Status.Should().Be(TaskStatus.Blocked);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TransitionTo_ShouldRejectMissingOrWhitespaceBlockedComment(string? comment)
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTaskInStatus(TaskStatus.ToDo);

        Action transition = () => task.TransitionTo(TaskStatus.Blocked, comment);

        transition.Should().Throw<DomainRuleException>();
        task.Status.Should().Be(TaskStatus.ToDo);
    }

    [Fact]
    public void TransitionTo_ShouldRejectBlockedCommentLongerThan255Characters()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTaskInStatus(TaskStatus.ToDo);

        Action transition = () => task.TransitionTo(TaskStatus.Blocked, new string('a', 256));

        transition.Should().Throw<DomainRuleException>();
        task.Status.Should().Be(TaskStatus.ToDo);
    }

    [Fact]
    public void TransitionTo_ShouldAcceptBlockedCommentAt255Characters()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTaskInStatus(TaskStatus.ToDo);

        task.TransitionTo(TaskStatus.Blocked, new string('a', 255));

        task.Status.Should().Be(TaskStatus.Blocked);
    }

    [Theory]
    [InlineData(TaskStatus.ToDo, TaskStatus.Done)]
    [InlineData(TaskStatus.InProgress, TaskStatus.Done)]
    [InlineData(TaskStatus.InReview, TaskStatus.ToDo)]
    [InlineData(TaskStatus.Blocked, TaskStatus.Done)]
    [InlineData(TaskStatus.Blocked, TaskStatus.Blocked)]
    [InlineData(TaskStatus.Done, TaskStatus.InProgress)]
    [InlineData(TaskStatus.Done, TaskStatus.Blocked)]
    public void TransitionTo_ShouldRejectDisallowedTransitionsWithoutChangingStatus(
        TaskStatus initialStatus,
        TaskStatus newStatus)
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTaskInStatus(initialStatus);

        Action transition = () => task.TransitionTo(newStatus, "A reason");

        transition.Should().Throw<DomainRuleException>();
        task.Status.Should().Be(initialStatus);
    }

    [Fact]
    public void TransitionTo_ShouldSetClosedAtInUtcWhenEnteringDone()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = CreateTaskInStatus(TaskStatus.InReview);

        task.TransitionTo(TaskStatus.Done);

        task.ClosedAt.Should().NotBeNull();
        task.ClosedAt!.Value.Kind.Should().Be(DateTimeKind.Utc);
        task.ClosedAt.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void NewTask_ShouldStartInToDoWithoutClosedAt()
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = new();

        task.Status.Should().Be(TaskStatus.ToDo);
        task.ClosedAt.Should().BeNull();
    }

    private static Mycroft.Server.Domain.Entities.Workspace.Task CreateTaskInStatus(TaskStatus status)
    {
        Mycroft.Server.Domain.Entities.Workspace.Task task = new();
        if (status is TaskStatus.InProgress or TaskStatus.InReview or TaskStatus.Done)
        {
            task.TransitionTo(TaskStatus.InProgress);
        }

        if (status is TaskStatus.InReview or TaskStatus.Done)
        {
            task.TransitionTo(TaskStatus.InReview);
        }

        if (status == TaskStatus.Blocked)
        {
            task.TransitionTo(TaskStatus.Blocked, "Initial reason");
        }

        if (status == TaskStatus.Done)
        {
            task.TransitionTo(TaskStatus.Done);
        }

        return task;
    }
}