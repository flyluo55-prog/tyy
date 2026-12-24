using System.Text.Json;
using System.Text.Json.Serialization;
using TYY.Editor.Core.Nodes;
using TYY.Editor.Document.Nodes;

namespace TYY.Editor.Document.Serialization;

/// <summary>
/// Serializes document nodes using an explicit $type discriminator.
/// Unknown discriminators fail fast instead of silently dropping document content.
/// </summary>
internal sealed class DocumentNodeJsonConverter : JsonConverter<DocumentNode>
{
    private static readonly IReadOnlyDictionary<string, Type> NodeTypes =
        new Dictionary<string, Type>(StringComparer.Ordinal)
        {
            ["section"] = typeof(SectionNode),
            ["heading"] = typeof(HeadingNode),
            ["paragraph"] = typeof(ParagraphNode),
            ["text"] = typeof(TextRunNode),
            ["table"] = typeof(TableNode),
            ["tableRow"] = typeof(TableRowNode),
            ["tableCell"] = typeof(TableCellNode)
        };

    public override DocumentNode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var json = JsonDocument.ParseValue(ref reader);
        var root = json.RootElement;

        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("$type", out var discriminatorElement))
        {
            throw new JsonException("Every document child node must contain a '$type' discriminator.");
        }

        var discriminator = discriminatorElement.GetString();
        if (discriminator is null || !NodeTypes.TryGetValue(discriminator, out var nodeType))
            throw new JsonException($"Unknown document node discriminator '{discriminator}'.");

        var node = JsonSerializer.Deserialize(root.GetRawText(), nodeType, options) as DocumentNode;
        return node ?? throw new JsonException($"Could not deserialize document node '{discriminator}'.");
    }

    public override void Write(Utf8JsonWriter writer, DocumentNode value, JsonSerializerOptions options)
    {
        if (!NodeTypes.ContainsKey(value.Type))
            throw new JsonException($"Unsupported document node type '{value.Type}'.");

        var element = JsonSerializer.SerializeToElement(value, value.GetType(), options);
        writer.WriteStartObject();
        writer.WriteString("$type", value.Type);

        foreach (var property in element.EnumerateObject())
        {
            if (property.NameEquals("$type"))
                continue;

            property.WriteTo(writer);
        }

        writer.WriteEndObject();
    }
}
