using TYY.Editor.Document.Schema;

namespace TYY.Editor.Document.Serialization;

public sealed class DocumentValidationException : Exception
{
    public DocumentValidationException(IReadOnlyList<DocumentValidationIssue> issues)
        : base("The document does not satisfy the TYY document schema: " +
               string.Join("; ", issues.Select(issue => $"{issue.Code}: {issue.Message}")))
    {
        Issues = issues;
    }

    public IReadOnlyList<DocumentValidationIssue> Issues { get; }
}
