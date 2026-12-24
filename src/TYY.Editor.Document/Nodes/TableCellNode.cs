using TYY.Editor.Core.Nodes;

namespace TYY.Editor.Document.Nodes;

public sealed class TableCellNode : ContainerNode
{
    public override string Type => "tableCell";

    public int ColSpan { get; set; } = 1;

    public int RowSpan { get; set; } = 1;

    public string? Width { get; set; }
}
