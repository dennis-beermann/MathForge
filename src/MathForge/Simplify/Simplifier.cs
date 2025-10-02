namespace MathForge;

/// <summary>
/// Provides methods for simplifying expression trees (constant folding, neutral element removal, etc.).
/// </summary>
public static class Simplifier
{
    /// <summary>
    /// Simplifies the expression, returning a reduced equivalent expression.
    /// </summary>
    /// <param name="expr">The expression to simplify.</param>
    /// <param name="opt">Optional simplification options; if null, <see cref="SimplifyOptions.Default"/> is used.</param>
    /// <returns>The simplified expression.</returns>
    public static Expr Simplify(this Expr expr, SimplifyOptions? opt = null)
    {
        opt ??= SimplifyOptions.Default;
        return VisitSimplify(expr, opt);
    }

    private static Expr VisitSimplify(Expr expr, SimplifyOptions opt)
    {
        return expr switch
        {
            ConstExpr => expr,
            UnaryExpr u => VisitSimplifyUnary(u, opt),
            BinaryExpr b => VisitSimplifyBinary(b, opt),
            _ => expr
        };
    }

    private static Expr VisitSimplifyUnary(UnaryExpr u, SimplifyOptions opt)
    {
        var arg = VisitSimplify(u.Arg, opt);

        if (opt.FoldConstants && arg is ConstExpr c)
        {
            return u.Op switch
            {
                UnaryOp.Pos => c,                           // +(c) => c
                UnaryOp.Neg => new ConstExpr(-c.Value),     // -(c) => -c
                _ => u
            };
        }

        if (opt.PositiveUnary && u.Op == UnaryOp.Pos)
        {
            return arg; // +(x) => x
        }

        if (opt.DoubleNegatives && u.Op == UnaryOp.Neg && arg is UnaryExpr { Op: UnaryOp.Neg } inner)
        {
            return inner.Arg; // -(-x) => x
        }

        return ReferenceEquals(arg, u.Arg) ? u : new UnaryExpr(u.Op, arg);
    }

    private static Expr VisitSimplifyBinary(BinaryExpr b, SimplifyOptions opt)
    {
        var left = VisitSimplify(b.Left, opt);
        var right = VisitSimplify(b.Right, opt);

        if (opt.FoldConstants && left is ConstExpr lc && right is ConstExpr rc)
        {
            return b.Op switch
            {
                BinaryOp.Add => FoldIfFinite(lc.Value + rc.Value, new BinaryExpr(b.Op, left, right)), // lc+rc
                BinaryOp.Sub => FoldIfFinite(lc.Value - rc.Value, new BinaryExpr(b.Op, left, right)), // lc-rc
                BinaryOp.Mul => FoldIfFinite(lc.Value * rc.Value, new BinaryExpr(b.Op, left, right)), // lc*rc
                BinaryOp.Div => FoldIfFinite(lc.Value / rc.Value, new BinaryExpr(b.Op, left, right)), // lc/rc
                BinaryOp.Pow => TryFoldPow(lc.Value, rc.Value, out var pow)                           // lc^rc
                    ? new ConstExpr(pow)
                    : new BinaryExpr(b.Op, left, right),
                _ => b
            };
        }

        if (opt.NeutralElements)
        {
            switch (b.Op)
            {
                case BinaryOp.Add:
                    if (right is ConstExpr { Value: 0.0 }) return left;
                    if (left is ConstExpr { Value: 0.0 }) return right;
                    break;

                case BinaryOp.Sub:
                    if (right is ConstExpr { Value: 0.0 }) return left;
                    if (left is ConstExpr { Value: 0.0 }) return new UnaryExpr(UnaryOp.Neg, right);
                    break;

                case BinaryOp.Mul:
                    if (right is ConstExpr { Value: 1.0 }) return left;
                    if (left is ConstExpr { Value: 1.0 }) return right;
                    break;

                case BinaryOp.Div:
                    if (right is ConstExpr { Value: 1.0 }) return left;
                    break;

                case BinaryOp.Pow:
                    if (right is ConstExpr { Value: 1.0 }) return left;
                    break;
            }
        }

        if (!ReferenceEquals(left, b.Left) || !ReferenceEquals(right, b.Right))
            {
                return new BinaryExpr(b.Op, left, right);
            }

        return b;
    }

    private static bool TryFoldPow(double a, double b, out double result)
    {
        // Zero base
        if (a == 0.0)
        {
            if (b > 0.0) { result = 0.0; return true; } // 0^b (b>0) = 0
            result = 0.0; return false;                 // 0^b (b<=0)
        }

        // Negative base
        if (a < 0.0 && !Numeric.IsExactInteger(b))
        {
            result = 0.0; return false; // a^b (a<0, b not int)
        }

        // Otherwise
        var p = Math.Pow(a, b);
        if (!Numeric.IsFinite(p)) { result = 0.0; return false; }
        p = Numeric.NormalizeSignedZero(p);
        result = p; return true;
    }

    private static Expr FoldIfFinite(double v, Expr fallback)
    {
        if (!Numeric.IsFinite(v))
            return fallback;

        var vn = Numeric.NormalizeSignedZero(v);
        return new ConstExpr(vn);
    }
}