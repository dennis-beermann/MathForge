namespace MathForge;

/// <summary>
/// Represents an issue detected during well-definedness validation of a predicate.
/// </summary>
/// <param name="Kind">The classification of the well-definedness issue.</param>
/// <param name="Pred">The predicate in which the issue was found.</param>
/// <param name="Message">A human-readable description of the issue.</param>
/// <param name="Path">A sequence of indices describing the location within the predicate's structure.</param>
public sealed record WellDefPredIssue(
    WellDefPredIssueKind Kind,
    Pred Pred,
    string Message,
    IReadOnlyList<int> Path
);