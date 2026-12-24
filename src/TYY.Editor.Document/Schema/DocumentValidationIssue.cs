namespace TYY.Editor.Document.Schema;

public sealed record DocumentValidationIssue(
    string Code,
    string Message,
    string? NodeId = null,
    string? Path = null);
