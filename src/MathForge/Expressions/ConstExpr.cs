namespace MathForge;

/// <summary>
/// Represents a numeric constant expression (non-NaN, non-Infinity) in the expression tree.
/// </summary>
public sealed record class ConstExpr : Expr
{
    /// <summary>The numeric value of the constant expression.</summary>
    public double Value { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConstExpr"/> class.
    /// </summary>
    /// <param name="value">
    /// The numeric value of the constant expression (must not be NaN or Infinity).
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when the value is NaN or Infinity.
    /// </exception>
    public ConstExpr(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            throw new ArgumentException("ConstExpr cannot be NaN or Infinity.", nameof(value));
        this.Value = value;
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}
