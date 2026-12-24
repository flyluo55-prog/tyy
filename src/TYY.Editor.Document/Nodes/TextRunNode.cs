using TYY.Editor.Core.Nodes;

namespace TYY.Editor.Document.Nodes;

public sealed class TextRunNode : DocumentNode
{
    public override string Type => "text";

    public string Content { get; set; } = "";

    public TextStyle Style { get; set; } = new();
}
