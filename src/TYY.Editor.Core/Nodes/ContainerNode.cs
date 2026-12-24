namespace TYY.Editor.Core.Nodes;

/// <summary>
/// A node that owns an ordered collection of child nodes.
/// Child legality is defined by the document schema, not by this collection.
/// </summary>
public abstract class ContainerNode : DocumentNode
{
    protected ContainerNode()
    {
    }

    protected ContainerNode(string id) : base(id)
    {
    }

    public List<DocumentNode> Children { get; } = [];

    public void Add(DocumentNode child)
    {
        ArgumentNullException.ThrowIfNull(child);
        Children.Add(child);
    }

    public bool Remove(DocumentNode child) => Children.Remove(child);
}
