using System;
using System.Linq;
using MathForge;
using Xunit;

namespace MathForge.Tests.Simplify.Predicates;

public class SimplifyCmpPredTests
{
    private static ConstExpr C(double v) => new(v);

    [Fact]
    public void Eq_ConstConst_Folds_To_True_When_Enabled()
    {
        var p = new CmpPred(C(2), CmpOp.Eq, C(2));
        var opt = new SimplifyOptions { FoldConstants = true };

        var result = CmpPredSimplifier.SimplifyCmpPred(p, opt); // folds Eq for consts. :contentReference[oaicite:1]{index=1}

        var cp = Assert.IsType<ConstPred>(result);
        Assert.True(cp.Value);
    }

    [Fact]
    public void Eq_ConstConst_Folds_To_False_When_Enabled()
    {
        var p = new CmpPred(C(2), CmpOp.Eq, C(3));
        var opt = new SimplifyOptions { FoldConstants = true };

        var result = CmpPredSimplifier.SimplifyCmpPred(p, opt); // folds Eq for consts. :contentReference[oaicite:2]{index=2}

        var cp = Assert.IsType<ConstPred>(result);
        Assert.False(cp.Value);
    }

    [Fact]
    public void Le_ConstConst_Folds_Correctly_When_Enabled()
    {
        var trueCase = new CmpPred(C(2), CmpOp.Le, C(3));
        var falseCase = new CmpPred(C(5), CmpOp.Le, C(4));
        var opt = new SimplifyOptions { FoldConstants = true };

        var r1 = CmpPredSimplifier.SimplifyCmpPred(trueCase, opt);  // folds Le for consts. :contentReference[oaicite:3]{index=3}
        var r2 = CmpPredSimplifier.SimplifyCmpPred(falseCase, opt);

        Assert.True(Assert.IsType<ConstPred>(r1).Value);
        Assert.False(Assert.IsType<ConstPred>(r2).Value);
    }

    [Fact]
    public void Ge_ConstConst_Folds_Correctly_When_Enabled()
    {
        var trueCase = new CmpPred(C(5), CmpOp.Ge, C(4));
        var falseCase = new CmpPred(C(2), CmpOp.Ge, C(7));
        var opt = new SimplifyOptions { FoldConstants = true };

        var r1 = CmpPredSimplifier.SimplifyCmpPred(trueCase, opt);  // folds Ge for consts. :contentReference[oaicite:4]{index=4}
        var r2 = CmpPredSimplifier.SimplifyCmpPred(falseCase, opt);

        Assert.True(Assert.IsType<ConstPred>(r1).Value);
        Assert.False(Assert.IsType<ConstPred>(r2).Value);
    }

    [Fact]
    public void Fold_Disabled_Does_Not_Fold_ConstConst()
    {
        var p = new CmpPred(C(2), CmpOp.Eq, C(2));
        var opt = new SimplifyOptions { FoldConstants = false };

        var result = CmpPredSimplifier.SimplifyCmpPred(p, opt); // first 'if' not taken; no child change => returns p. :contentReference[oaicite:5]{index=5}

        Assert.Same(p, result);
    }

    [Fact]
    public void Unsupported_Op_With_ConstConst_IsNotFolded()
    {
        // auto-pick an op that is NOT folded by the simplifier
        var all = Enum.GetValues(typeof(CmpOp)).Cast<CmpOp>();
        var unsupported = all.FirstOrDefault(op => op is not (CmpOp.Eq or CmpOp.Le or CmpOp.Ge));

        // If your enum only has Eq/Le/Ge, there is no unsupported op -> nothing to test.
        if (unsupported is CmpOp.Eq || unsupported is CmpOp.Le || unsupported is CmpOp.Ge)
            return;

        var p   = new CmpPred(new ConstExpr(2), unsupported, new ConstExpr(3));
        var opt = new SimplifyOptions { FoldConstants = true };

        var result = CmpPredSimplifier.SimplifyCmpPred(p, opt); // should NOT fold for unsupported ops. :contentReference[oaicite:1]{index=1}

        // 1) Not folded to a boolean predicate:
        var q = Assert.IsType<CmpPred>(result);

        // 2) Same operator and child semantics (structural equality, not reference identity):
        Assert.Equal(p.Op, q.Op);
        Assert.Equal(p.Left,  q.Left);
        Assert.Equal(p.Right, q.Right);
    }
}