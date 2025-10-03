namespace MathForge;

/// <summary>
/// Provides functionality to extract a linear form (consisting of a constant and sum of coefficients multiplied with symbolic expressions) from an expression if possible.
/// </summary>
public static class SymbLinearFormExtractor
{
    /// <summary>
    /// Attempts to extract a linear form (constant and a sum of coefficients multiplied with symbolic expressions) from an expression.
    /// </summary>
    /// <param name="expr">The expression to analyze.</param>
    /// <param name="linearForm">Outputs the extracted linear form when the method returns true.</param>
    /// <returns>True if the expression is linear; otherwise false.</returns>
    public static bool TryExtract(Expr expr, out SymbLinearForm linearForm)
    {
        var coeffs = new Dictionary<SymbExpr, double>();
        var ok = VisitTryExtract(expr, 1.0, coeffs, out var constant);
        linearForm = ok ? new SymbLinearForm(constant, coeffs) : default!;
        return ok;
    }

    private static bool VisitTryExtract(Expr expr, double scale, Dictionary<SymbExpr, double> coeffs, out double constant)
    {
        constant = 0.0;

        switch (expr)
        {
            case ConstExpr k:
                constant += scale * k.Value;
                return true;

            case SymbExpr s:
                coeffs[s] = (coeffs.TryGetValue(s, out var a) ? a : 0.0) + scale;
                return true;

            case UnaryExpr { Op: UnaryExprOp.Pos, Arg: var arg }:
                return VisitTryExtract(arg, scale, coeffs, out constant);

            case UnaryExpr { Op: UnaryExprOp.Neg, Arg: var arg }:
                return VisitTryExtract(arg, -scale, coeffs, out constant);

            case BinaryExpr { Op: BinaryExprOp.Add, Left: var left, Right: var right }:
                var coeffsLeftAdd = new Dictionary<SymbExpr, double>(coeffs);
                var coeffsRightAdd = new Dictionary<SymbExpr, double>(coeffs);
                if (!VisitTryExtract(left, scale, coeffsLeftAdd, out var cLeftAdd))
                {
                    constant = 0.0; return false;
                }
                if (!VisitTryExtract(right, scale, coeffsRightAdd, out var cRightAdd))
                {
                    constant = 0.0; return false;
                }
                MergeInto(coeffs, coeffsLeftAdd);
                MergeInto(coeffs, coeffsRightAdd);
                constant = cLeftAdd + cRightAdd;
                return true;

            case BinaryExpr { Op: BinaryExprOp.Sub, Left: var left, Right: var right }:
                var coeffsLeftSub = new Dictionary<SymbExpr, double>(coeffs);
                var coeffsRightSub = new Dictionary<SymbExpr, double>(coeffs);
                if (!VisitTryExtract(left, scale, coeffsLeftSub, out var cLeftSub))
                {
                    constant = 0.0; return false;
                }
                if (!VisitTryExtract(right, -scale, coeffsRightSub, out var cRightSub))
                {
                    constant = 0.0; return false;
                }
                MergeInto(coeffs, coeffsLeftSub);
                MergeInto(coeffs, coeffsRightSub);
                constant = cLeftSub + cRightSub;
                return true;

            case BinaryExpr { Op: BinaryExprOp.Mul, Left: var left, Right: var right }:
                if (left is ConstExpr cLeft)
                    return VisitTryExtract(right, scale * cLeft.Value, coeffs, out constant);
                if (right is ConstExpr cRight)
                    return VisitTryExtract(left, scale * cRight.Value, coeffs, out constant);
                return false;

            case BinaryExpr { Op: BinaryExprOp.Div, Left: var left, Right: ConstExpr right }:
                if (right.Value != 0.0)
                    return VisitTryExtract(left, scale / right.Value, coeffs, out constant);
                return false;

            default:
                return false;
        }
    }

    private static void MergeInto(Dictionary<SymbExpr, double> target, Dictionary<SymbExpr, double> source)
    {
        foreach (var kv in source)
            target[kv.Key] = target.TryGetValue(kv.Key, out var cur) ? cur + kv.Value : kv.Value;
    }
}
