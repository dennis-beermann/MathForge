namespace MathForge;

/// <summary>
/// Provides methods for simplifying expression trees (constant folding, neutral element removal, etc.).
/// </summary>
public static class ExprSimplifier
{
    /// <summary>
    /// Simplifies the expression, returning a reduced equivalent expression.
    /// </summary>
    /// <param name="expr">The expression to simplify.</param>
    /// <param name="opt">Optional simplification options; if null, <see cref="SimplifyOptions.Default"/> is used.</param>
    /// <returns>The simplified expression.</returns>
    public static Expr SimplifyExpr(this Expr expr, SimplifyOptions? opt = null)
    {
        opt ??= SimplifyOptions.Default;
        return VisitSimplifyExpr(expr, opt);
    }

    private static Expr VisitSimplifyExpr(Expr expr, SimplifyOptions opt)
    {
        return expr switch
        {
            ConstExpr => expr,
            UnaryExpr u => UnaryExprSimplifier.SimplifyUnaryExpr(u, opt),
            BinaryExpr b => BinaryExprSimplifier.SimplifyBinaryExpr(b, opt),
            ContPwlExpr p => ContPwlExprSimplifier.SimplifyContPwlExpr(p, opt),
            AbsExpr a => AbsExprSimplifier.SimplifyAbsExpr(a, opt),
            _ => expr
        };
    }

    internal static Expr FoldIfFinite(double v, Expr fallback)
    {
        if (!Numeric.IsFinite(v))
            return fallback;

        var vn = Numeric.NormalizeSignedZero(v);
        return new ConstExpr(vn);
    }
}