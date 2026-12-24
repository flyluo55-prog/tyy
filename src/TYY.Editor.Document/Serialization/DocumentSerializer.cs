using System.Text.Json;
using TYY.Editor.Document.Nodes;
using TYY.Editor.Document.Schema;

namespace TYY.Editor.Document.Serialization;

/// <summary>
/// Version-one JSON persistence boundary for TYY documents.
/// Serialization validates before writing; deserialization validates after reading.
/// </summary>
public sealed class DocumentSerializer
{
    private readonly DocumentSchema _schema;
    private readonly JsonSerializerOptions _options;

    public DocumentSerializer(DocumentSchema? schema = null, bool writeIndented = true)
    {
        _schema = schema ?? new DocumentSchema();
        _options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            WriteIndented = writeIndented,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
        _options.Converters.Add(new DocumentNodeJsonConverter());
    }

    public string Serialize(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);
        EnsureValid(document);
        return JsonSerializer.Serialize(document, _options);
    }

    public Document Deserialize(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        var document = JsonSerializer.Deserialize<Document>(json, _options)
            ?? throw new JsonException("The JSON payload did not contain a document.");

        EnsureValid(document);
        return document;
    }

    private void EnsureValid(Document document)
    {
        var validation = _schema.Validate(document);
        if (!validation.IsValid)
            throw new DocumentValidationException(validation.Issues);
    }
}
