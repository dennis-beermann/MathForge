// WellDefinednessException.cs
using System;
using System.Collections.Generic;
using System.Text;

namespace MathForge;

/// <summary>
/// Thrown when a predicate is not mathematically well-defined.
/// Carries all detected issues and the offending root predicate.
/// </summary>
public sealed class WellDefPredException : Exception
{
    /// <summary>
    /// Gets the root predicate that failed the well-definedness validation.
    /// </summary>
    public Pred Root { get; }

    /// <summary>
    /// Gets the collection of detected well-definedness issues for the root predicate.
    /// </summary>
    public IReadOnlyList<WellDefPredIssue> Issues { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="WellDefPredException"/> class with the offending root predicate and its detected issues.
    /// </summary>
    /// <param name="root">The root predicate that failed the well-definedness validation.</param>
    /// <param name="issues">The collection of detected well-definedness issues associated with the root predicate.</param>
    public WellDefPredException(Pred root, IReadOnlyList<WellDefPredIssue> issues)
        : base(BuildMessage(issues))
    {
        Root = root;
        Issues = issues;
    }

    private static string BuildMessage(IReadOnlyList<WellDefPredIssue> issues)
    {
        var sb = new StringBuilder();
        _ = sb.Append("Predicate is not well-defined (")
            .Append(issues.Count)
            .AppendLine(" issue(s)):");
        for (int i = 0; i < issues.Count; i++)
        {
            // If WellDefinednessIssue overrides ToString(), this prints a nice line;
            // otherwise, adjust to use properties like issue.Message / issue.Path.
            _ = sb.Append("  ").Append(i + 1).Append(". ")
                .AppendLine(issues[i]?.ToString());
        }
        return sb.ToString();
    }
}