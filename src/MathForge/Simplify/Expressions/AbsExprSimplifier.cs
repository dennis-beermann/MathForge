namespace MathForge;

internal static class AbsExprSimplifier
{
    internal static Expr SimplifyAbsExpr(AbsExpr a, SimplifyOptions opt)
    {
        var arg = ExprSimplifier.SimplifyExpr(a.Arg, opt);

        if (opt.FoldConstants && arg is ConstExpr c)
        {
            return ExprSimplifier.FoldIfFinite(Math.Abs(c.Value), a);
        }

        if (arg is UnaryExpr { Op: UnaryExprOp.Neg } neg)
        {
            return new AbsExpr(neg.Arg); // |-x| => |x|
        }

        if (arg is AbsExpr inner)
        {
            return inner; // | |x| | => |x|
        }

        if (!ReferenceEquals(arg, a.Arg))
            return new AbsExpr(arg);

        return a;
    }
}