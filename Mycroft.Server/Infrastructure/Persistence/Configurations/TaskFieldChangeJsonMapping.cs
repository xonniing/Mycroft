using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Mycroft.Server.Domain.Entities.CrossCutting;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations;

internal static class TaskFieldChangeJsonMapping
{
    private static readonly JsonSerializerOptions JSON_OPTIONS = CreateJsonOptions();

    public static ValueConverter<IReadOnlyList<TaskFieldChange>, string> Converter { get; } = new(
        changes => Serialize(changes),
        json => Deserialize(json));

    public static ValueConverter<IReadOnlyList<TaskFieldChange>?, string> NullableConverter { get; } = new(
        changes => Serialize(changes),
        json => Deserialize(json));

    public static ValueComparer<IReadOnlyList<TaskFieldChange>?> Comparer { get; } = new(
        (left, right) => AreEqual(left, right),
        changes => GetHashCode(changes),
        changes => CreateSnapshot(changes));

    private static JsonSerializerOptions CreateJsonOptions()
    {
        JsonSerializerOptions options = new(JsonSerializerDefaults.Web);
        options.Converters.Add(new TaskFieldChangeConverter());
        return options;
    }

    private static string Serialize(IReadOnlyList<TaskFieldChange>? changes)
    {
        return JsonSerializer.Serialize(changes, JSON_OPTIONS);
    }

    private static bool AreEqual(
        IReadOnlyList<TaskFieldChange>? left,
        IReadOnlyList<TaskFieldChange>? right)
    {
        if (left == null || right == null)
        {
            return left == right;
        }

        return Serialize(left) == Serialize(right);
    }

    private static int GetHashCode(IReadOnlyList<TaskFieldChange>? changes)
    {
        return changes == null ? 0 : Serialize(changes).GetHashCode();
    }

    private static IReadOnlyList<TaskFieldChange>? CreateSnapshot(IReadOnlyList<TaskFieldChange>? changes)
    {
        return changes == null ? null : Deserialize(Serialize(changes));
    }

    private static IReadOnlyList<TaskFieldChange> Deserialize(string json)
    {
        List<TaskFieldChange> changes = JsonSerializer.Deserialize<List<TaskFieldChange>>(json, JSON_OPTIONS) ?? [];
        return Array.AsReadOnly(changes.ToArray());
    }

    private sealed class TaskFieldChangeConverter : JsonConverter<TaskFieldChange>
    {
        public override TaskFieldChange Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            JsonElement value = document.RootElement;

            return new TaskFieldChange(
                value.GetProperty("field").GetString()!,
                ReadScalar(value.GetProperty("previousValue")),
                ReadScalar(value.GetProperty("newValue")));
        }

        public override void Write(Utf8JsonWriter writer, TaskFieldChange value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("field", value.Field);
            WriteScalar(writer, "previousValue", value.PreviousValue, options);
            WriteScalar(writer, "newValue", value.NewValue, options);
            writer.WriteEndObject();
        }

        private static object? ReadScalar(JsonElement value)
        {
            return value.ValueKind switch
            {
                JsonValueKind.Null => null,
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Number when value.TryGetInt32(out int number) => number,
                _ => throw new JsonException("Task field changes must contain scalar values.")
            };
        }

        private static void WriteScalar(
            Utf8JsonWriter writer,
            string propertyName,
            object? value,
            JsonSerializerOptions options)
        {
            writer.WritePropertyName(propertyName);
            if (value is null)
            {
                writer.WriteNullValue();
                return;
            }

            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}