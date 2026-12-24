using TYY.Editor.Core.Nodes;

namespace TYY.Editor.Document.Nodes;

public sealed class TableNode : ContainerNode
{
    public override string Type => "table";

    public string? WidthMode { get; set; } = "auto";
}
