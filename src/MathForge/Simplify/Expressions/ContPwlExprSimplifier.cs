namespace MathForge;

internal static class ContPwlExprSimplifier
{
    internal static Expr SimplifyContPwlExpr(ContPwlExpr p, SimplifyOptions opt)
    {
        var arg = ExprSimplifier.SimplifyExpr(p.Arg, opt);

        if (opt.FoldConstants && arg is ConstExpr c)
        {
            var y = p.Evaluate(c.Value);
            return ExprSimplifier.FoldIfFinite(y, p);
        }

        if (!ReferenceEquals(arg, p.Arg))
        {
            return ContPwlExpr.Create(arg, p.Nodes, p.Values, p.Extrapolation, p.Eps);
        }

        return p;
    }    
}
