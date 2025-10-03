namespace MathForge;

/// <summary>
/// Represents a validation rule that can inspect a predicate and reports issues related to well-definedness.
/// </summary>
internal interface IWellDefPredRule
{
    /// <summary>
    /// Performs validation on the provided predicate and appends any discovered issues to the supplied list.
    /// </summary>
    /// <param name="pred">The predicate to validate.</param>
    /// <param name="issues">The collection to which any discovered well-definedness issues will be added.</param>
    /// <param name="path">The path (indices) indicating the location within the predicate tree where the issues were found.</param>
    void Check(Pred pred, List<WellDefPredIssue> issues, IReadOnlyList<int> path);
}
