using MathForge;

namespace MathOpt;

/// <summary>
/// Represents a conditional expression that evaluates a predicate and returns one of two branch expressions.
/// </summary>
public sealed record class IfElseExpr : Expr
{
    /// <summary>
    /// Condition determining which branch is selected.
    /// </summary>
    public required Pred Condition { get; init; }

    /// <summary>
    /// Expression returned when <see cref="Condition"/> is true.
    /// </summary>
    public required Expr WhenTrue { get; init; }

    /// <summary>
    /// Expression returned when <see cref="Condition"/> is false.
    /// </summary>
    public required Expr WhenFalse { get; init; }

    private IfElseExpr() { }

    /// <summary>
    /// Creates a new conditional expression that evaluates <paramref name="condition"/> and yields
    /// <paramref name="whenTrue"/> when it is true, otherwise <paramref name="whenFalse"/>.
    /// </summary>
    /// <param name="condition">Predicate determining which branch is selected.</param>
    /// <param name="whenTrue">Expression returned when <paramref name="condition"/> is true.</param>
    /// <param name="whenFalse">Expression returned when <paramref name="condition"/> is false.</param>
    /// <returns>A new <see cref="IfElseExpr"/> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any argument is null.</exception>
    public static IfElseExpr Create(Pred condition, Expr whenTrue, Expr whenFalse)
    {
        if (condition is null) throw new ArgumentNullException(nameof(condition));
        if (whenTrue is null) throw new ArgumentNullException(nameof(whenTrue));
        if (whenFalse is null) throw new ArgumentNullException(nameof(whenFalse));
        return new IfElseExpr { Condition = condition, WhenTrue = whenTrue, WhenFalse = whenFalse };
    }
}