namespace MathForge;

internal static class CmpPredSimplifier
{
    internal static Pred SimplifyCmpPred(CmpPred p, SimplifyOptions opt)
    {
        var left = ExprSimplifier.SimplifyExpr(p.Left, opt);
        var right = ExprSimplifier.SimplifyExpr(p.Right, opt);

        if (opt.FoldConstants && left is ConstExpr lc && right is ConstExpr rc)
        {
            return p.Op switch
            {
                CmpOp.Eq => lc.Value == rc.Value, // lc==rc
                CmpOp.Le => lc.Value <= rc.Value, // lc<=rc
                CmpOp.Ge => lc.Value >= rc.Value, // lc>=rc
                _ => p
            };
        }

        if (!ReferenceEquals(left, p.Left) || !ReferenceEquals(right, p.Right))
            return new CmpPred(left, p.Op, right);

        return p;
    }
    
}