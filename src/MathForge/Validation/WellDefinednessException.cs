// WellDefinednessException.cs
using System;
using System.Collections.Generic;
using System.Text;

namespace MathForge;

/// <summary>
/// Thrown when an expression is not mathematically well-defined.
/// Carries all detected issues and the offending root expression.
/// </summary>
public sealed class WellDefinednessException : Exception
{
    /// <summary>
    /// Gets the root expression that failed the well-definedness validation.
    /// </summary>
    public Expr Root { get; }

    /// <summary>
    /// Gets the collection of detected well-definedness issues for the root expression.
    /// </summary>
    public IReadOnlyList<WellDefinednessIssue> Issues { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="WellDefinednessException"/> class with the offending root expression and its detected issues.
    /// </summary>
    /// <param name="root">The root expression that failed the well-definedness validation.</param>
    /// <param name="issues">The collection of detected well-definedness issues associated with the root expression.</param>
    public WellDefinednessException(Expr root, IReadOnlyList<WellDefinednessIssue> issues)
        : base(BuildMessage(issues))
    {
        Root = root;
        Issues = issues;
    }

    private static string BuildMessage(IReadOnlyList<WellDefinednessIssue> issues)
    {
        var sb = new StringBuilder();
        _ = sb.Append("Expression is not well-defined (")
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