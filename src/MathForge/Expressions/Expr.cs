namespace MathForge;

/// <summary>
/// Base type for all expression nodes.
/// </summary>
public abstract record class Expr
{
    /// <summary>
    /// Implicitly converts the specified <see cref="double"/> value into a <see cref="ConstExpr"/>.
    /// </summary>
    /// <param name="v">The numeric constant value.</param>
    /// <returns>A <see cref="ConstExpr"/> representing the provided value.</returns>
    public static implicit operator Expr(double v) => new ConstExpr(v);

    /// <summary>
    /// Implicitly converts the specified <see cref="int"/> value into a <see cref="ConstExpr"/>.
    /// </summary>
    /// <param name="v">The numeric constant value.</param>
    /// <returns>A <see cref="ConstExpr"/> representing the provided value.</returns>
    public static implicit operator Expr(int v) => new ConstExpr(v);

    /// <summary>
    /// Implicitly converts the specified <see cref="float"/> value into a <see cref="ConstExpr"/>.
    /// </summary>
    /// <param name="v">The numeric constant value.</param>
    /// <returns>A <see cref="ConstExpr"/> representing the provided value.</returns>
    public static implicit operator Expr(float v) => new ConstExpr(v);

    /// <summary>
    /// Creates a unary plus expression (no-op) for the specified operand.
    /// </summary>
    /// <param name="arg">The operand.</param>
    /// <returns>A <see cref="UnaryExpr"/> representing +arg.</returns>
    public static Expr operator +(Expr arg) => new UnaryExpr(UnaryExprOp.Pos, arg);
    
    /// <summary>
    /// Creates a unary negation expression for the specified operand.
    /// </summary>
    /// <param name="arg">The operand.</param>
    /// <returns>A <see cref="UnaryExpr"/> representing -arg.</returns>
    public static Expr operator -(Expr arg) => new UnaryExpr(UnaryExprOp.Neg, arg);

    /// <summary>
    /// Creates an addition expression representing <paramref name="left"/> + <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The left operand.</param>
    /// <param name="right">The right operand.</param>
    /// <returns>A <see cref="BinaryExpr"/> representing the sum of the two operands.</returns>
    public static Expr operator +(Expr left, Expr right) => new BinaryExpr(BinaryExprOp.Add, left, right);

    /// <summary>
    /// Creates a subtraction expression representing <paramref name="left"/> - <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The left operand.</param>
    /// <param name="right">The right operand.</param>
    /// <returns>A <see cref="BinaryExpr"/> representing the difference of the two operands.</returns>
    public static Expr operator -(Expr left, Expr right) => new BinaryExpr(BinaryExprOp.Sub, left, right);

    /// <summary>
    /// Creates a multiplication expression representing <paramref name="left"/> * <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The left operand.</param>
    /// <param name="right">The right operand.</param>
    /// <returns>A <see cref="BinaryExpr"/> representing the product of the two operands.</returns>
    public static Expr operator *(Expr left, Expr right) => new BinaryExpr(BinaryExprOp.Mul, left, right);

    /// <summary>
    /// Creates a division expression representing <paramref name="left"/> / <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The left operand (dividend).</param>
    /// <param name="right">The right operand (divisor).</param>
    /// <returns>A <see cref="BinaryExpr"/> representing the quotient of the two operands.</returns>
    public static Expr operator /(Expr left, Expr right) => new BinaryExpr(BinaryExprOp.Div, left, right);

    /// <summary>
    /// Creates an exponentiation expression representing <paramref name="left"/> raised to <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The base expression.</param>
    /// <param name="right">The exponent expression.</param>
    /// <returns>A <see cref="BinaryExpr"/> representing the power operation.</returns>
    public static Expr operator ^(Expr left, Expr right) => new BinaryExpr(BinaryExprOp.Pow, left, right);
    
}
