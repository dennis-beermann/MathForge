namespace MathForge;

/// <summary>
/// Represents a comparison predicate consisting of a left expression, a comparison operator, and a right expression.
/// </summary>
public sealed record class CmpPred : Pred
{
    /// <summary>
    /// Gets the left-hand side expression in the comparison.
    /// </summary>
    public Expr Left { get; init; }

    /// <summary>
    /// Gets the comparison operator applied between Left and Right.
    /// </summary>
    public CmpOp Op { get; init; }

    /// <summary>
    /// Gets the right-hand side expression in the comparison.
    /// </summary>
    public Expr Right { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CmpPred"/> class with the specified expressions and comparison operator.
    /// </summary>
    /// <param name="left">The left-hand side expression.</param>
    /// <param name="op">The comparison operator applied between the expressions.</param>
    /// <param name="right">The right-hand side expression.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="left"/> or <paramref name="right"/> is null.</exception>
        public CmpPred(Expr left, CmpOp op, Expr right)
        {
            Left = left ?? throw new ArgumentNullException(nameof(left));
            Op = op;
            Right = right ?? throw new ArgumentNullException(nameof(right));
        }

    /// <summary>
    /// Returns a string representation of the comparison predicate in the form (Left Op Right).
    /// </summary>
    public override string ToString() => $"({Left} {Op} {Right})";
}