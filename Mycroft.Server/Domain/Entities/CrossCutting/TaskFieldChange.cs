namespace Mycroft.Server.Domain.Entities.CrossCutting;

/// <summary>
/// Describes an immutable scalar value change on a task.
/// </summary>
public sealed class TaskFieldChange
{
    /// <summary>
    /// Creates an immutable change between supported task-field scalar values.
    /// </summary>
    /// <param name="field">The changed task field.</param>
    /// <param name="previousValue">The value before the change.</param>
    /// <param name="newValue">The value after the change.</param>
    public TaskFieldChange(string field, object? previousValue, object? newValue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        ValidateScalarValue(previousValue, nameof(previousValue));
        ValidateScalarValue(newValue, nameof(newValue));

        Field = field;
        PreviousValue = previousValue;
        NewValue = newValue;
    }

    public string Field { get; }
    public object? PreviousValue { get; }
    public object? NewValue { get; }

    private static void ValidateScalarValue(object? value, string parameterName)
    {
        if (value is not null and not string and not Guid and not int and not DateTime and not Enum)
        {
            throw new ArgumentException("Task field changes require immutable scalar values.", parameterName);
        }
    }
}