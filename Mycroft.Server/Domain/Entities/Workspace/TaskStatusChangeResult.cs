namespace Mycroft.Server.Domain.Entities.Workspace;

public enum TaskStatusChangeOutcome
{
    Changed,
    NoOp,
    NotAvailable,
    Conflict,
    ProjectArchived
}

/// <summary>
/// Represents the outcome of an attempted task status transition.
/// </summary>
public sealed record TaskStatusChangeResult(TaskStatusChangeOutcome Outcome)
{
    /// <summary>
    /// Creates a result for a persisted status transition.
    /// </summary>
    /// <returns>The changed status result.</returns>
    public static TaskStatusChangeResult Changed() => new(TaskStatusChangeOutcome.Changed);

    /// <summary>
    /// Creates a result for a status request that made no change.
    /// </summary>
    /// <returns>The no-op status result.</returns>
    public static TaskStatusChangeResult NoOp() => new(TaskStatusChangeOutcome.NoOp);

    /// <summary>
    /// Creates a result for a task that is unavailable to the organization.
    /// </summary>
    /// <returns>The unavailable status result.</returns>
    public static TaskStatusChangeResult NotAvailable() => new(TaskStatusChangeOutcome.NotAvailable);

    /// <summary>
    /// Creates a result for a transition rejected because of a concurrent change.
    /// </summary>
    /// <returns>The conflict status result.</returns>
    public static TaskStatusChangeResult Conflict() => new(TaskStatusChangeOutcome.Conflict);

    /// <summary>
    /// Creates a result for a transition rejected because its project is archived.
    /// </summary>
    /// <returns>The archived-project status result.</returns>
    public static TaskStatusChangeResult ProjectArchived() => new(TaskStatusChangeOutcome.ProjectArchived);
}