using TYY.Editor.Core.Nodes;

namespace TYY.Editor.Document.Nodes;

public sealed class ParagraphNode : ContainerNode
{
    public override string Type => "paragraph";

    public string? StyleName { get; set; }
}
