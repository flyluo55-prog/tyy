namespace TYY.Editor.Document.Models;

/// <summary>
/// Business metadata for a document. Patient identifiers and clinical content
/// should be handled according to the host EMR's privacy and access policies.
/// </summary>
public sealed class DocumentMetadata
{
    public string Title { get; set; } = "未命名病历";

    public string? DocumentCode { get; set; }

    public string? TemplateId { get; set; }

    public string? PatientId { get; set; }

    public string? EncounterId { get; set; }

    public string? AuthorId { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public int SchemaVersion { get; set; } = 1;
}
