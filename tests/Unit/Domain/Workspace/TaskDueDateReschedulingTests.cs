using FluentAssertions;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Xunit;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.UnitTests.Domain.Workspace;

public sealed class TaskDueDateReschedulingTests
{
    [Fact]
    public void RescheduleDueDate_ShouldPreserveTimeAndOtherTaskFields()
    {
        DateTime currentDueDate = new(2026, 11, 14, 17, 45, 30, DateTimeKind.Local);
        DateTime targetDate = new(2026, 11, 19, 9, 0, 0, DateTimeKind.Local);
        WorkspaceTask task = CreateTask(currentDueDate);

        IReadOnlyList<TaskFieldChange> changes = task.RescheduleDueDate(targetDate);

        task.DueDate.Should().Be(new DateTime(2026, 11, 19, 17, 45, 30, DateTimeKind.Local));
        task.Title.Should().Be("Task title");
        task.Description.Should().Be("Task description");
        task.ProjectId.Should().Be(Guid.Parse("11111111-1111-4111-8111-111111111111"));
        changes.Should().ContainSingle().Which.Should().Match<TaskFieldChange>(change =>
            change.Field == nameof(WorkspaceTask.DueDate)
            && Equals(change.PreviousValue, currentDueDate)
            && Equals(change.NewValue, task.DueDate));
    }

    [Fact]
    public void RescheduleDueDate_ShouldRejectTaskWithoutDueDate()
    {
        WorkspaceTask task = CreateTask(null);

        Action reschedule = () => task.RescheduleDueDate(new DateTime(2026, 11, 19));

        reschedule.Should().Throw<DomainRuleException>()
            .WithMessage("A task without a due date cannot be rescheduled from the calendar.");
        task.DueDate.Should().BeNull();
    }

    private static WorkspaceTask CreateTask(DateTime? dueDate)
    {
        WorkspaceTask task = new()
        {
            Id = Guid.Parse("22222222-2222-4222-8222-222222222222"),
            Title = "Task title",
            Description = "Task description",
            ProjectId = Guid.Parse("11111111-1111-4111-8111-111111111111"),
            DueDate = dueDate
        };
        task.SetEstimatedHours(3);
        return task;
    }
}