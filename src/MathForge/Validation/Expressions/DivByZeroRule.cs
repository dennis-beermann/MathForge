using System.Collections.Generic;

namespace MathForge;

internal sealed class DivByZeroRule : IWellDefExprRule
{
    public void Check(Expr expr, List<WellDefExprIssue> issues, IReadOnlyList<int> path)
    {
        if (expr is BinaryExpr { Op: BinaryExprOp.Div, Right: ConstExpr { Value: 0.0 } } b)
        {
            issues.Add(new WellDefExprIssue(
                Kind: WellDefExprIssueKind.DivisionByZero,
                Expr: b,
                Message: "Division by zero.",
                Path: path.Count == 0 ? Array.Empty<int>() : path.ToArray()
            ));
        }
    }
}
