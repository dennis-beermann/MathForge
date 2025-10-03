namespace MathForge;

internal sealed class ExprValidRule : IWellDefPredRule
{
    private readonly IExprValidator _exprValidator;

    public ExprValidRule(IExprValidator exprValidator)
        => _exprValidator = exprValidator ?? throw new ArgumentNullException(nameof(exprValidator));

    public void Check(Pred pred, List<WellDefPredIssue> issues, IReadOnlyList<int> path)
    {
        if (pred is not CmpPred c) return;

        // Validate LEFT expression subtree
        var leftIssues = _exprValidator.Validate(c.Left);
        if (leftIssues.Count > 0)
        {
            foreach (var li in leftIssues)
                issues.Add(MapExprIssueToPredIssue(li, pred, path, childIndex: 0));
        }

        // Validate RIGHT expression subtree
        var rightIssues = _exprValidator.Validate(c.Right);
        if (rightIssues.Count > 0)
        {
            foreach (var ri in rightIssues)
                issues.Add(MapExprIssueToPredIssue(ri, pred, path, childIndex: 1));
        }
    }

    private static WellDefPredIssue MapExprIssueToPredIssue(
        WellDefExprIssue exprIssue,
        Pred owner,
        IReadOnlyList<int> pathPrefix,
        int childIndex)
    {
        // Build predicate path: current predicate path + [childIndex] + exprIssue.Path
        var combined = new List<int>(pathPrefix.Count + 1 + exprIssue.Path.Count);
        combined.AddRange(pathPrefix);
        combined.Add(childIndex);
        combined.AddRange(exprIssue.Path);

        // Use exprIssue.ToString() if you don't expose a Message property.
        var message = exprIssue.ToString();

        return new WellDefPredIssue(
            Kind: WellDefPredIssueKind.ExprSubtreeInvalid,
            Pred: owner,
            Message: message,
            Path: combined
        );
    }
}