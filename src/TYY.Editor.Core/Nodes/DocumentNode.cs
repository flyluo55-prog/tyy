namespace TYY.Editor.Core.Nodes;

/// <summary>
/// Base type for every node that can be stored in a TYY document.
/// Nodes are identified independently from their position in the tree.
/// </summary>
public abstract class DocumentNode
{
    protected DocumentNode()
    {
        Id = Guid.NewGuid().ToString("N");
    }

    protected DocumentNode(string id)
    {
        Id = string.IsNullOrWhiteSpace(id)
            ? throw new ArgumentException("A node ID cannot be empty.", nameof(id))
            : id;
    }

    public string Id { get; init; }

    /// <summary>
    /// Stable discriminator used by schema validation and serialization.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public abstract string Type { get; }
}
