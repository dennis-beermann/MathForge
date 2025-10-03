namespace MathForge;

internal static class BinaryExprSimplifier
{
    internal static Expr SimplifyBinaryExpr(BinaryExpr b, SimplifyOptions opt)
    {
        var left = ExprSimplifier.SimplifyExpr(b.Left, opt);
        var right = ExprSimplifier.SimplifyExpr(b.Right, opt);

        if (opt.FoldConstants && left is ConstExpr lc && right is ConstExpr rc)
        {
            return b.Op switch
            {
                BinaryExprOp.Add => ExprSimplifier.FoldIfFinite(lc.Value + rc.Value, new BinaryExpr(b.Op, left, right)), // lc+rc
                BinaryExprOp.Sub => ExprSimplifier.FoldIfFinite(lc.Value - rc.Value, new BinaryExpr(b.Op, left, right)), // lc-rc
                BinaryExprOp.Mul => ExprSimplifier.FoldIfFinite(lc.Value * rc.Value, new BinaryExpr(b.Op, left, right)), // lc*rc
                BinaryExprOp.Div => ExprSimplifier.FoldIfFinite(lc.Value / rc.Value, new BinaryExpr(b.Op, left, right)), // lc/rc
                BinaryExprOp.Pow => TryFoldPow(lc.Value, rc.Value, out var pow)                           // lc^rc
                    ? new ConstExpr(pow)
                    : new BinaryExpr(b.Op, left, right),
                _ => b
            };
        }

        if (opt.NeutralElements)
        {
            switch (b.Op)
            {
                case BinaryExprOp.Add:
                    if (right is ConstExpr { Value: 0.0 }) return left;
                    if (left is ConstExpr { Value: 0.0 }) return right;
                    break;

                case BinaryExprOp.Sub:
                    if (right is ConstExpr { Value: 0.0 }) return left;
                    if (left is ConstExpr { Value: 0.0 }) return new UnaryExpr(UnaryExprOp.Neg, right);
                    break;

                case BinaryExprOp.Mul:
                    if (right is ConstExpr { Value: 1.0 }) return left;
                    if (left is ConstExpr { Value: 1.0 }) return right;
                    break;

                case BinaryExprOp.Div:
                    if (right is ConstExpr { Value: 1.0 }) return left;
                    break;

                case BinaryExprOp.Pow:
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
}
