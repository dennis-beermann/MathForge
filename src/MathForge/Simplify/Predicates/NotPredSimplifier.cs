namespace MathForge;

internal static class NotPredSimplifier
{
    internal static Pred SimplifyNotPred(NotPred p, SimplifyOptions opt)
    {
        var arg = PredSimplifier.SimplifyPred(p.Arg, opt);

        if (opt.DoubleNots && arg is NotPred inner)
            return inner.Arg; // !!(p) => p

        if (!ReferenceEquals(arg, p.Arg))
            return new NotPred(arg);

        return p;
    }
}