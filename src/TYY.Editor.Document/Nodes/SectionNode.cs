using TYY.Editor.Core.Nodes;

namespace TYY.Editor.Document.Nodes;

public sealed class SectionNode : ContainerNode
{
    public override string Type => "section";

    public string Title { get; set; } = "";
}
