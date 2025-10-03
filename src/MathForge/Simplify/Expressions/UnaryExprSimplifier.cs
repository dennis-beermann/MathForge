namespace MathForge;

internal static class UnaryExprSimplifier
{
    internal static Expr SimplifyUnaryExpr(UnaryExpr u, SimplifyOptions opt)
    {
        var arg = ExprSimplifier.SimplifyExpr(u.Arg, opt);

        if (opt.FoldConstants && arg is ConstExpr c)
        {
            return u.Op switch
            {
                UnaryExprOp.Pos => c,                           // +(c) => c
                UnaryExprOp.Neg => new ConstExpr(-c.Value),     // -(c) => -c
                _ => u
            };
        }

        if (opt.PositiveUnary && u.Op == UnaryExprOp.Pos)
            return arg; // +(x) => x

        if (opt.DoubleNegatives && u.Op == UnaryExprOp.Neg && arg is UnaryExpr { Op: UnaryExprOp.Neg } inner)
            return inner.Arg; // -(-x) => x

        if (!ReferenceEquals(arg, u.Arg))
            return new UnaryExpr(u.Op, arg);

        return u;
    }    
}
