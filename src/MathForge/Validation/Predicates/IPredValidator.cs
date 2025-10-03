using System.Collections.Generic;

namespace MathForge;

/// <summary>
/// Validates a Pred instance and returns any well-definedness issues found.
/// </summary>
public interface IPredValidator
{
    /// <summary>
    /// Validates the supplied predicate and returns any well-definedness issues discovered.
    /// </summary>
    /// <param name="pred">The predicate instance to validate.</param>
    /// <returns>
    /// A read-only list of well-definedness issues; the list is empty if the predicate is well-defined.
    /// </returns>
    IReadOnlyList<WellDefPredIssue> Validate(Pred pred);
}