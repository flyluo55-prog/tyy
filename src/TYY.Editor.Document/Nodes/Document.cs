using TYY.Editor.Core.Nodes;
using TYY.Editor.Document.Models;

namespace TYY.Editor.Document.Nodes;

public sealed class Document : ContainerNode
{
    public override string Type => "document";

    public DocumentMetadata Metadata { get; set; } = new();
}
