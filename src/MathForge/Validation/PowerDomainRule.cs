using System.Collections.Generic;

namespace MathForge;

internal sealed class PowerDomainRule : IWellDefinednessRule
{
    public void Check(Expr expr, List<WellDefinednessIssue> issues, IReadOnlyList<int> path)
    {
        if (expr is not BinaryExpr { Op: BinaryOp.Pow } pow)
            return;

        if (pow.Left  is not ConstExpr lc) return;
        if (pow.Right is not ConstExpr rc) return;

        double a = lc.Value;  // base
        double b = rc.Value;  // exponent

        // Case 1: 0^0 or 0^negative -> undefined
        if (a == 0.0)
        {
            if (b <= 0.0)
            {
                issues.Add(new WellDefinednessIssue(
                    WellDefinednessIssueKind.PowerZeroToNonPositive,
                    expr,
                    "0 to a nonpositive exponent is undefined.",
                    path.Count == 0 ? Array.Empty<int>() : path.ToArray()
                ));
                return;
            }
            // 0^positive is fine (=> 0), no issue.
            return;
        }

        // Case 2: negative base with non-integer exponent -> not real
        if (a < 0.0 && !Numeric.IsExactInteger(b))
        {
            issues.Add(new WellDefinednessIssue(
                WellDefinednessIssueKind.PowerNegativeToNonInteger,
                expr,
                "Negative base raised to a non-integer exponent is not real-valued.",
                path.Count == 0 ? Array.Empty<int>() : path.ToArray()
            ));
        }
    }

    
}
