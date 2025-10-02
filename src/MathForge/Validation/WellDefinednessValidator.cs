using System.Collections.Generic;

namespace MathForge;

/// <summary>
/// Validates expression trees for mathematical well-definedness of expressions.
/// </summary>
internal sealed class WellDefinednessValidator : IExprValidator
{
    private const int DefaultPathCapacity = 8;

    private readonly IWellDefinednessRule[] _rules = new IWellDefinednessRule[]
    {
        new DivisionByZeroRule(),
        new PowerDomainRule(),
    };

    /// <summary>
    /// Validates the provided expression tree and throws a <see cref="WellDefinednessException"/>
    /// if any well-definedness issues are detected.
    /// </summary>
    /// <param name="expr">The root expression to validate.</param>
    public void ValidateOrThrow(Expr expr)
    {
        var issues = Validate(expr);
        if (issues.Count > 0)
            throw new WellDefinednessException(expr, issues);
    }

    /// <summary>
    /// Validates the provided expression tree and returns any issues where well-definedness is violated.
    /// </summary>
    /// <param name="expr">The root expression to validate.</param>
    /// <returns>A read-only list of well-definedness issues detected; empty if none.</returns>
    public IReadOnlyList<WellDefinednessIssue> Validate(Expr expr)
    {
        var issues = new List<WellDefinednessIssue>();
        Visit(expr, issues, path: new List<int>(DefaultPathCapacity));
        return issues;
    }

    private void Visit(Expr expr, List<WellDefinednessIssue> issues, List<int> path)
    {
        // Apply all rules to the current expression node
        foreach (var rule in _rules) rule.Check(expr, issues, path);

        // Recurse into child nodes
        switch (expr)
        {
            case ConstExpr:
                return;
            case UnaryExpr u:
                path.Add(0);
                Visit(u.Arg, issues, path);
                path.RemoveAt(path.Count - 1);
                return;
            case BinaryExpr b:
                path.Add(0);
                Visit(b.Left, issues, path);
                path[path.Count - 1] = 1;
                Visit(b.Right, issues, path);
                path.RemoveAt(path.Count - 1);
                return;
            default:
                return;
        }
    }
}