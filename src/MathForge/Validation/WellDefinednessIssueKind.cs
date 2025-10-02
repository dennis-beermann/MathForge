namespace MathForge;

/// <summary>
/// Represents the different kinds of well-definedness issues that can occur during mathematical operations.
/// </summary>
public enum WellDefinednessIssueKind
{
    /// <summary>An attempt was made to divide by zero.</summary>
    DivisionByZero,
    /// <summary>An attempt was made to raise zero to a non-positive exponent.</summary>
    PowerZeroToNonPositive,
    /// <summary>An attempt was made to raise a negative base to a non-integer exponent.</summary>
    PowerNegativeToNonInteger,
}
