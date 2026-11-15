using FluentAssertions;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Entities.CrossCutting;
using TaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using Xunit;

namespace Mycroft.Server.UnitTests.Domain.Workspace;

public sealed class TaskDueDateUpdateTests
{
    [Fact]
    public void UpdateEditableFields_ShouldAssignDueDateAtMidnight()
    {
        WorkspaceTask task = CreateTask(null);
        DateTime dueDate = new(2026, 11, 15);

        IReadOnlyList<TaskFieldChange> changes = UpdateDueDate(task, dueDate);

        task.DueDate.Should().Be(dueDate);
        changes.Should().ContainSingle().Which.Should().Match<TaskFieldChange>(change =>
            change.Field == nameof(WorkspaceTask.DueDate)
            && Equals(change.PreviousValue, null)
            && Equals(change.NewValue, dueDate));
    }

    [Fact]
    public void UpdateEditableFields_ShouldModifyDueDate()
    {
        DateTime previousDueDate = new(2026, 11, 14);
        DateTime dueDate = new(2026, 11, 15);
        WorkspaceTask task = CreateTask(previousDueDate);

        IReadOnlyList<TaskFieldChange> changes = UpdateDueDate(task, dueDate);

        task.DueDate.Should().Be(dueDate);
        changes.Should().ContainSingle().Which.Should().Match<TaskFieldChange>(change =>
            change.Field == nameof(WorkspaceTask.DueDate)
            && Equals(change.PreviousValue, previousDueDate)
            && Equals(change.NewValue, dueDate));
    }

    [Fact]
    public void UpdateEditableFields_ShouldClearDueDate()
    {
        DateTime previousDueDate = new(2026, 11, 14);
        WorkspaceTask task = CreateTask(previousDueDate);

        IReadOnlyList<TaskFieldChange> changes = UpdateDueDate(task, null);

        task.DueDate.Should().BeNull();
        changes.Should().ContainSingle().Which.Should().Match<TaskFieldChange>(change =>
            change.Field == nameof(WorkspaceTask.DueDate)
            && Equals(change.PreviousValue, previousDueDate)
            && change.NewValue == null);
    }

    [Fact]
    public void UpdateEditableFields_ShouldReturnNoChanges_WhenDueDateIsUnchanged()
    {
        DateTime dueDate = new(2026, 11, 14);
        WorkspaceTask task = CreateTask(dueDate);

        IReadOnlyList<TaskFieldChange> changes = UpdateDueDate(task, dueDate);

        task.DueDate.Should().Be(dueDate);
        changes.Should().BeEmpty();
    }

    private static WorkspaceTask CreateTask(DateTime? dueDate)
    {
        WorkspaceTask task = new()
        {
            Title = "Task title",
            Description = "Task description",
            ProjectId = Guid.NewGuid(),
            DueDate = dueDate
        };
        task.SetEstimatedHours(2);
        return task;
    }

    private static IReadOnlyList<TaskFieldChange> UpdateDueDate(WorkspaceTask task, DateTime? dueDate)
    {
        return task.UpdateEditableFields(
            task.Title,
            task.Description,
            task.EstimatedHours,
            task.ProjectId,
            TaskStatus.ToDo,
            null,
            dueDate);
    }
}