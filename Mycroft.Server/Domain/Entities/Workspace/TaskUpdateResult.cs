using Mycroft.Server.Domain.Entities.CrossCutting;

namespace Mycroft.Server.Domain.Entities.Workspace;

public enum TaskUpdateOutcome
{
    Updated,
    NoOp,
    NotAvailable,
    Conflict,
    ProjectArchived
}

/// <summary>
/// Represents the outcome of an attempted task update and its effective changes.
/// </summary>
public sealed class TaskUpdateResult
{
    private TaskUpdateResult(TaskUpdateOutcome outcome, IEnumerable<TaskFieldChange>? changes = null)
    {
        Outcome = outcome;
        Changes = Array.AsReadOnly(changes?.ToArray() ?? []);
    }

    public TaskUpdateOutcome Outcome { get; }
    public IReadOnlyList<TaskFieldChange> Changes { get; }

    /// <summary>
    /// Creates a result for an update that changed at least one field.
    /// </summary>
    /// <param name="changes">The fields changed by the update.</param>
    /// <returns>The applied update result.</returns>
    public static TaskUpdateResult Updated(IEnumerable<TaskFieldChange> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);
        TaskFieldChange[] effectiveChanges = changes.ToArray();
        if (effectiveChanges.Length == 0)
        {
            throw new ArgumentException("An applied update must contain changes.", nameof(changes));
        }

        return new TaskUpdateResult(TaskUpdateOutcome.Updated, effectiveChanges);
    }

    /// <summary>
    /// Creates a result for an update that did not change any field.
    /// </summary>
    /// <returns>The no-op update result.</returns>
    public static TaskUpdateResult NoOp() => new(TaskUpdateOutcome.NoOp);

    /// <summary>
    /// Creates a result for a task that is unavailable to the organization.
    /// </summary>
    /// <returns>The unavailable update result.</returns>
    public static TaskUpdateResult NotAvailable() => new(TaskUpdateOutcome.NotAvailable);

    /// <summary>
    /// Creates a result for an update rejected because of a concurrent change.
    /// </summary>
    /// <returns>The conflict update result.</returns>
    public static TaskUpdateResult Conflict() => new(TaskUpdateOutcome.Conflict);

    /// <summary>
    /// Creates a result for an update rejected because its project is archived.
    /// </summary>
    /// <returns>The archived-project update result.</returns>
    public static TaskUpdateResult ProjectArchived() => new(TaskUpdateOutcome.ProjectArchived);
}