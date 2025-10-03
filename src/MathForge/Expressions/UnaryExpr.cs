namespace MathForge;

/// <summary>
/// Represents a unary expression consisting of a single operator applied to one argument expression.
/// </summary>
public sealed record class UnaryExpr : Expr
{
    /// <summary>The operator of the expression.</summary>
    public UnaryExprOp Op { get; init; }
    /// <summary>The argument of the expression.</summary>
    public Expr Arg { get; init; }
    /// <summary>
    /// Initializes a new instance of the <see cref="UnaryExpr"/> class with the specified operator and argument expression.
    /// </summary>
    /// <param name="op">The unary operator to apply.</param>
    /// <param name="arg">The operand expression the operator is applied to.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="arg"/> is null.</exception>
    public UnaryExpr(UnaryExprOp op, Expr arg)
    {
        Op = op;
        Arg = arg ?? throw new ArgumentNullException(nameof(arg));
    }
}
