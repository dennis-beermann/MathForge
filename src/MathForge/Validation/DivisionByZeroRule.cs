using System.Collections.Generic;

namespace MathForge;

internal sealed class DivisionByZeroRule : IWellDefinednessRule
{
    public void Check(Expr expr, List<WellDefinednessIssue> issues, IReadOnlyList<int> path)
    {
        if (expr is BinaryExpr { Op: BinaryOp.Div, Right: ConstExpr { Value: 0.0 } } b)
        {
            issues.Add(new WellDefinednessIssue(
                Kind: WellDefinednessIssueKind.DivisionByZero,
                Expr: b,
                Message: "Division by zero.",
                Path: path.Count == 0 ? Array.Empty<int>() : path.ToArray()
            ));
        }
    }
}
