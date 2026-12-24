namespace TYY.Editor.Document.Schema;

public sealed class DocumentValidationResult
{
    private readonly List<DocumentValidationIssue> _issues = [];

    public IReadOnlyList<DocumentValidationIssue> Issues => _issues;

    public bool IsValid => _issues.Count == 0;

    internal void Add(string code, string message, string? nodeId = null, string? path = null)
        => _issues.Add(new DocumentValidationIssue(code, message, nodeId, path));
}
