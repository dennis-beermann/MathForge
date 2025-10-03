namespace MathForge;

/// <summary>
/// Represents the different kinds of well-definedness issues that can occur in predicates.
/// </summary>
public enum WellDefPredIssueKind
{
    /// <summary>
    /// The issue originates from a non–well-defined expression which is part of the predicate.
    /// </summary>
    ExprSubtreeInvalid,
}
