namespace MathForge;

/// <summary>
/// Represents a binary expression composed of a left and right operand combined with a binary operator.
/// </summary>
public sealed record class BinaryExpr : Expr
{
    /// <summary>
    /// Gets the binary operator applied to the left and right operands.
    /// </summary>
    public BinaryExprOp Op { get; init; }

    /// <summary>
    /// Gets the left operand of the binary expression.
    /// </summary>
    public Expr Left { get; init; }

    /// <summary>
    /// Gets the right operand of the binary expression.
    /// </summary>
    public Expr Right { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryExpr"/> class.
    /// </summary>
    /// <param name="op">The binary operator.</param>
    /// <param name="left">The left operand.</param>
    /// <param name="right">The right operand.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="left"/> or <paramref name="right"/> is null.</exception>
    public BinaryExpr(BinaryExprOp op, Expr left, Expr right)
    {
        Op = op;
        Left = left ?? throw new ArgumentNullException(nameof(left));
        Right = right ?? throw new ArgumentNullException(nameof(right));
    }
}