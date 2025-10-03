namespace MathForge;

/// <summary>
/// Provides extension methods for simplifying predicate (Pred) instances.
/// </summary>
public static class PredSimplifier
{
    /// <summary>
    /// Simplifies the specified predicate using the provided options or default options when null.
    /// </summary>
    /// <param name="pred">The predicate to simplify.</param>
    /// <param name="opt">Optional simplification options; if null, default options are used.</param>
    /// <returns>The simplified predicate.</returns>
    public static Pred SimplifyPred(this Pred pred, SimplifyOptions? opt = null)
    {
        opt ??= SimplifyOptions.Default;
        return VisitSimplifyPred(pred, opt);
    }

    private static Pred VisitSimplifyPred(Pred pred, SimplifyOptions opt)
    {
        return pred switch
        {
            CmpPred r => CmpPredSimplifier.SimplifyCmpPred(r, opt),
            NotPred n => NotPredSimplifier.SimplifyNotPred(n, opt),
            _ => pred
        };
    }
}