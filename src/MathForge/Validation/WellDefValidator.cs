using System.Collections.Generic;

namespace MathForge;

/// <summary>
/// Validates expression trees for mathematical well-definedness of expressions.
/// </summary>
internal sealed class WellDefValidator : IExprValidator, IPredValidator
{
    private const int DefaultPathCapacity = 8;

    private readonly IWellDefExprRule[] _exprRules = new IWellDefExprRule[]
    {
        new DivByZeroRule(),
        new PowDomainRule(),
    };

    private readonly IWellDefPredRule[] _predRules;
    
    public WellDefValidator()
    {
        _predRules = new IWellDefPredRule[]
        {
            new ExprValidRule(this),
        };
    }

    /// <summary>
    /// Validates the provided expression tree and throws a <see cref="WellDefExprException"/>
    /// if any well-definedness issues are detected.
    /// </summary>
    /// <param name="expr">The root expression to validate.</param>
    public void ValidateOrThrow(Expr expr)
    {
        var issues = Validate(expr);
        if (issues.Count > 0)
            throw new WellDefExprException(expr, issues);
    }

    /// <summary>
    /// Validates the provided predicate tree and throws a <see cref="WellDefPredException"/>
    /// if any well-definedness issues are detected.
    /// </summary>
    /// <param name="pred">The root predicate to validate.</param>
    /// <exception cref="WellDefPredException"></exception>
    public void ValidateOrThrow(Pred pred)
    {
        var issues = Validate(pred);
        if (issues.Count > 0)
            throw new WellDefPredException(pred, issues);
    }

    /// <summary>
    /// Validates the provided expression tree and returns any issues where well-definedness is violated.
    /// </summary>
    /// <param name="expr">The root expression to validate.</param>
    /// <returns>A read-only list of well-definedness issues detected; empty if none.</returns>
    public IReadOnlyList<WellDefExprIssue> Validate(Expr expr)
    {
        var issues = new List<WellDefExprIssue>();
        Visit(expr, issues, path: new List<int>(DefaultPathCapacity));
        return issues;
    }

    /// <summary>
    /// Validates the provided predicate tree and returns any issues where well-definedness is violated.
    /// </summary>
    /// <param name="pred">The root predicate to validate.</param>
    /// <returns>A read-only list of well-definedness issues detected; empty if none.</returns>
    public IReadOnlyList<WellDefPredIssue> Validate(Pred pred)
    {
        var issues = new List<WellDefPredIssue>();
        Visit(pred, issues, path: new List<int>(DefaultPathCapacity));
        return issues;
    }

    private void Visit(Expr expr, List<WellDefExprIssue> issues, List<int> path)
    {
        // Apply all rules to the current expression node
        foreach (var rule in _exprRules) rule.Check(expr, issues, path);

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

    private void Visit(Pred pred, List<WellDefPredIssue> issues, List<int> path)
    {
        // Apply all rules to the current predicate node
        foreach (var rule in _predRules) rule.Check(pred, issues, path);

        // Recurse into child nodes
        switch (pred)
        {
            case ConstPred:
                return;
            case NotPred n:
                path.Add(0);
                Visit(n.Arg, issues, path);
                path.RemoveAt(path.Count - 1);
                return;
            case BinaryPred b:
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

