using System.Collections.Generic;

namespace MathForge;

/// <summary>
/// Defines a validator capable of analyzing an expression and reporting discovered issues.
/// </summary>
public interface IExprValidator
{
    /// <summary>
    /// Validates the specified expression and returns any discovered issues.
    /// </summary>
    /// <param name="expr">The expression to validate.</param>
    /// <returns>A read-only list of issues with the expression (empty if none).</returns>
    IReadOnlyList<WellDefinednessIssue> Validate(Expr expr);
}