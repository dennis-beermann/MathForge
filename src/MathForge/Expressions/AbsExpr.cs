namespace MathForge;

/// <summary>
/// Represents an absolute value expression (|Arg|) within the expression tree.
/// </summary>
public sealed record class AbsExpr : Expr
{
    /// <summary>The expression whose absolute value is represented by this <see cref="AbsExpr"/>.</summary>
    public Expr Arg { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AbsExpr"/> class with the specified argument expression.
    /// </summary>
    /// <param name="arg">The expression whose absolute value is represented; must not be null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="arg"/> is null.</exception>
    public AbsExpr(Expr arg)
    {
        Arg = arg ?? throw new ArgumentNullException(nameof(arg));
    }

    /// <summary>
    /// Returns a string representation of the absolute value expression in the form abs(argument).
    /// </summary>
    public override string ToString() => $"abs({Arg})";
}