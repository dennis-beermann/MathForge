using System;
using Xunit;
using MathForge;

namespace MathForge.Tests.Simplify.Predicates;


// Minimal concrete Pred for testing (since Pred is an abstract record class).
// Value semantics via the single bool field.
file sealed record class BoolPred(bool Value) : Pred;

public sealed class NotPredSimplifierTests
{
    [Fact]
    public void DoubleNots_Eliminates_Double_Negation_When_Enabled()
    {
        var inner = new BoolPred(true);
        var p = new NotPred(new NotPred(inner));
        var opt = new SimplifyOptions { DoubleNots = true };

        var result = NotPredSimplifier.SimplifyNotPred(p, opt); // !!x -> x when enabled. :contentReference[oaicite:1]{index=1}

        var b = Assert.IsType<BoolPred>(result);
        Assert.Same(inner, b); // returns exactly the inner argument instance
    }

    [Fact]
    public void DoubleNots_Does_Not_Eliminate_When_Disabled_And_Child_Unchanged()
    {
        var inner = new BoolPred(true);
        var p = new NotPred(new NotPred(inner));
        var opt = new SimplifyOptions { DoubleNots = false };

        var result = NotPredSimplifier.SimplifyNotPred(p, opt); // no !! elimination. :contentReference[oaicite:2]{index=2}

        Assert.Same(p, result); // child unchanged => returns original node
    }

    [Fact]
    public void Rewraps_When_Child_Simplifies_To_Different_Node()
    {
        // Child is a comparison that constant-folds to ConstPred(true)
        // when expression/predicate folding is enabled upstream.
        // That makes arg != p.Arg, so the simplifier must return new NotPred(arg).
        var cmp = new CmpPred(new ConstExpr(2), CmpOp.Eq, new ConstExpr(2));
        var p = new NotPred(cmp);

        var opt = new SimplifyOptions
        {
            FoldConstants = true,  // enables folding of Eq(Const,const) inside the child
            DoubleNots = false
        };

        var result = NotPredSimplifier.SimplifyNotPred(p, opt); // arg changes -> new NotPred(arg). :contentReference[oaicite:3]{index=3}

        var np = Assert.IsType<NotPred>(result);
        var arg = Assert.IsType<ConstPred>(np.Arg);
        Assert.True(arg.Value);
        Assert.NotSame(p, result);
        Assert.NotSame(p.Arg, np.Arg);
    }

    [Fact]
    public void Triple_Not_Collapses_To_Single_Not_When_DoubleNots_Enabled()
    {
        // !!!x  =>  !x  (first two '!' collapse via inner call, then outer returns new NotPred(arg))
        var inner = new BoolPred(false);
        var p = new NotPred(new NotPred(new NotPred(inner)));
        var opt = new SimplifyOptions { DoubleNots = true };

        var result = NotPredSimplifier.SimplifyNotPred(p, opt); // collapses inner "!!". :contentReference[oaicite:4]{index=4}

        var np = Assert.IsType<NotPred>(result);
        Assert.Equal(inner, np.Arg); // structural equality is enough here
    }

    [Fact]
    public void DoubleNots_Enabled_But_Child_Not_NotPred_No_Elimination()
    {
        var inner = new BoolPred(true); // not a NotPred
        var p = new NotPred(inner);
        var opt = new SimplifyOptions { DoubleNots = true };

        var result = NotPredSimplifier.SimplifyNotPred(p, opt); // no !! to remove. :contentReference[oaicite:5]{index=5}

        Assert.Same(p, result); // child unchanged => returns original node
    }
}
