namespace MathForge;

/// <summary>
/// Represents a validation rule that can inspect an expression and reports issues related to well-definedness.
/// </summary>
internal interface IWellDefinednessRule
{
    /// <summary>
    /// Performs validation on the provided expression and appends any discovered issues to the supplied list.
    /// </summary>
    /// <param name="expr">The expression to validate.</param>
    /// <param name="issues">The collection to which any discovered well-definedness issues will be added.</param>
    /// <param name="path">The path (indices) indicating the location within the expression tree where the issues were found.</param>
    void Check(Expr expr, List<WellDefinednessIssue> issues, IReadOnlyList<int> path);
}
