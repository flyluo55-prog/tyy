using TYY.Editor.Core.Nodes;
using TYY.Editor.Document.Nodes;

namespace TYY.Editor.Document.Schema;

/// <summary>
/// Defines the legal parent-child relationships for the first EMR document schema.
/// This is deliberately separate from node classes so the model stays extensible.
/// </summary>
public sealed class DocumentSchema
{
    private static readonly IReadOnlyDictionary<string, HashSet<string>> AllowedChildren =
        new Dictionary<string, HashSet<string>>(StringComparer.Ordinal)
        {
            ["document"] = ["section"],
            ["section"] = ["heading", "paragraph", "table"],
            ["heading"] = ["text"],
            ["paragraph"] = ["text"],
            ["table"] = ["tableRow"],
            ["tableRow"] = ["tableCell"],
            ["tableCell"] = ["paragraph"]
        };

    public DocumentValidationResult Validate(Document? document)
    {
        var result = new DocumentValidationResult();

        if (document is null)
        {
            result.Add("DOC001", "Document cannot be null.");
            return result;
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        var visited = new HashSet<DocumentNode>(ReferenceEqualityComparer.Instance);

        ValidateNode(document, expectedParentType: null, "$", result, ids, visited);
        return result;
    }

    private static void ValidateNode(
        DocumentNode? node,
        string? expectedParentType,
        string path,
        DocumentValidationResult result,
        HashSet<string> ids,
        HashSet<DocumentNode> visited)
    {
        if (node is null)
        {
            result.Add("DOC002", "A child node cannot be null.", path: path);
            return;
        }

        if (!visited.Add(node))
        {
            result.Add("DOC003", "A document node cannot appear more than once in the tree or form a cycle.", node.Id, path);
            return;
        }

        if (string.IsNullOrWhiteSpace(node.Id))
            result.Add("DOC004", "Node ID cannot be empty.", node.Id, path);
        else if (!ids.Add(node.Id))
            result.Add("DOC005", $"Duplicate node ID '{node.Id}'.", node.Id, path);

        if (expectedParentType is not null &&
            (!AllowedChildren.TryGetValue(expectedParentType, out var allowed) || !allowed.Contains(node.Type)))
        {
            result.Add("DOC006", $"Node type '{node.Type}' is not allowed inside '{expectedParentType}'.", node.Id, path);
        }

        if (node is HeadingNode heading && heading.Level is < 1 or > 6)
            result.Add("DOC007", "Heading level must be between 1 and 6.", node.Id, path);

        if (node is TableCellNode cell && (cell.ColSpan < 1 || cell.RowSpan < 1))
            result.Add("DOC008", "Table cell spans must be greater than zero.", node.Id, path);

        if (node is TextRunNode text && text.Content is null)
            result.Add("DOC009", "Text content cannot be null.", node.Id, path);

        if (node is ContainerNode container)
        {
            for (var index = 0; index < container.Children.Count; index++)
            {
                ValidateNode(
                    container.Children[index],
                    node.Type,
                    $"{path}.children[{index}]",
                    result,
                    ids,
                    visited);
            }
        }
    }
}
