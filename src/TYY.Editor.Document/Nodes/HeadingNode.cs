using TYY.Editor.Core.Nodes;

namespace TYY.Editor.Document.Nodes;

public sealed class HeadingNode : ContainerNode
{
    public override string Type => "heading";

    public int Level { get; set; } = 2;
}
