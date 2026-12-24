using TYY.Editor.Core.Nodes;

namespace TYY.Editor.Document.Nodes;

public sealed class TableRowNode : ContainerNode
{
    public override string Type => "tableRow";

    public bool IsHeader { get; set; }
}
