namespace MathForge;

/// <summary>
/// Represents an issue encountered during well-definedness validation of an expression.
/// </summary>
/// <param name="Kind">The category or kind of the well-definedness issue.</param>
/// <param name="Expr">The expression node associated with the issue.</param>
/// <param name="Message">A human-readable description of the issue.</param>
/// <param name="Path">Optional index path from the root expression to this node.</param>
public sealed record WellDefinednessIssue(
    WellDefinednessIssueKind Kind,
    Expr Expr,
    string Message,
    IReadOnlyList<int> Path
);