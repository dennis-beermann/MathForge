using System;
using System.Linq;
using MathForge;
using Xunit;

namespace MathForge.Tests.Simplify;

public class SimplifierTests
{
    // ---------- Unary Simplification ----------

    [Fact]
    public void Unary_Folds_Constant_Pos_And_Neg()
    {
        // +(3) -> 3
        var pos = new UnaryExpr(UnaryOp.Pos, new ConstExpr(3));
        Assert.Equal(new ConstExpr(3), pos.Simplify());

        // -(5) -> -5
        var neg = new UnaryExpr(UnaryOp.Neg, new ConstExpr(5));
        Assert.Equal(new ConstExpr(-5), neg.Simplify());
    }

    [Fact]
    public void Unary_Pos_Removed_For_NonConstant_When_Enabled()
    {
        // With FoldConstants off, inner stays non-const; +x -> x
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = true, DoubleNegatives = false, NeutralElements = false };
        var inner = new BinaryExpr(BinaryOp.Add, new ConstExpr(1), new ConstExpr(2));
        var expr  = new UnaryExpr(UnaryOp.Pos, inner);

        var simplified = expr.Simplify(opt);
        Assert.Same(inner, simplified); // returns the same node
    }

    [Fact]
    public void Unary_Double_Negative_Removed_When_Enabled()
    {
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = false, DoubleNegatives = true, NeutralElements = false };
        var x   = new BinaryExpr(BinaryOp.Add, new ConstExpr(1), new ConstExpr(2)); // kept as non-const
        var expr = new UnaryExpr(UnaryOp.Neg, new UnaryExpr(UnaryOp.Neg, x));

        var simplified = expr.Simplify(opt);
        Assert.Same(x, simplified);
    }

    // ---------- Binary Constant Folding (finite-only) ----------

    [Fact]
    public void Binary_Folds_Constants_When_Result_Is_Finite()
    {
        Assert.Equal(new ConstExpr(5), new BinaryExpr(BinaryOp.Add, new ConstExpr(2), new ConstExpr(3)).Simplify());
        Assert.Equal(new ConstExpr(-1), new BinaryExpr(BinaryOp.Sub, new ConstExpr(2), new ConstExpr(3)).Simplify());
        Assert.Equal(new ConstExpr(6), new BinaryExpr(BinaryOp.Mul, new ConstExpr(2), new ConstExpr(3)).Simplify());
        Assert.Equal(new ConstExpr(3), new BinaryExpr(BinaryOp.Div, new ConstExpr(6), new ConstExpr(2)).Simplify());
    }

    [Fact]
    public void Binary_Does_Not_Fold_When_Result_Is_NonFinite()
    {
        // overflow: Max + Max -> Infinity -> keep as BinaryExpr
        var addOverflow = new BinaryExpr(BinaryOp.Add, new ConstExpr(double.MaxValue), new ConstExpr(double.MaxValue));
        Assert.IsType<BinaryExpr>(addOverflow.Simplify());

        // 1 / 0 -> Infinity -> keep as BinaryExpr
        var divByZero = new BinaryExpr(BinaryOp.Div, new ConstExpr(1), new ConstExpr(0));
        Assert.IsType<BinaryExpr>(divByZero.Simplify());
    }

    // ---------- Binary Neutral Elements (option-driven) ----------

    [Fact]
    public void Neutral_Elements_Are_Off_By_Default()
    {
        // With defaults, x+0 should NOT simplify (NeutralElements=false)
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = false, DoubleNegatives = false, NeutralElements = false };
        var x   = new UnaryExpr(UnaryOp.Neg, new ConstExpr(3)); // non-const when folding disabled
        var expr = new BinaryExpr(BinaryOp.Add, x, new ConstExpr(0));

        var simplified = expr.Simplify(opt);
        Assert.Same(expr, simplified); // unchanged node
    }

    [Fact]
    public void Neutral_Elements_Simplify_When_Enabled()
    {
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = false, DoubleNegatives = false, NeutralElements = true };
        var x   = new UnaryExpr(UnaryOp.Neg, new ConstExpr(3)); // keep as structural
        Assert.Same(x, new BinaryExpr(BinaryOp.Add, x, new ConstExpr(0)).Simplify(opt)); // x+0 -> x
        Assert.Same(x, new BinaryExpr(BinaryOp.Sub, x, new ConstExpr(0)).Simplify(opt)); // x-0 -> x
        Assert.Same(x, new BinaryExpr(BinaryOp.Mul, x, new ConstExpr(1)).Simplify(opt)); // x*1 -> x
        Assert.Same(x, new BinaryExpr(BinaryOp.Div, x, new ConstExpr(1)).Simplify(opt)); // x/1 -> x
        Assert.Same(x, new BinaryExpr(BinaryOp.Pow, x, new ConstExpr(1)).Simplify(opt)); // x^1 -> x
    }

    // ---------- Pow folding (conservative, exact-integer exponent for negative base) ----------

    [Fact]
    public void Pow_Folds_For_Safe_Cases()
    {
        Assert.Equal(new ConstExpr(8),   new BinaryExpr(BinaryOp.Pow, new ConstExpr(2),  new ConstExpr(3)).Simplify());
        Assert.Equal(new ConstExpr(0),   new BinaryExpr(BinaryOp.Pow, new ConstExpr(0),  new ConstExpr(5)).Simplify());
        Assert.Equal(new ConstExpr(-512),new BinaryExpr(BinaryOp.Pow, new ConstExpr(-8), new ConstExpr(3)).Simplify());
        Assert.Equal(new ConstExpr(64),  new BinaryExpr(BinaryOp.Pow, new ConstExpr(-8), new ConstExpr(2)).Simplify());
    }

    [Fact]
    public void Pow_Does_Not_Fold_For_Undefined_Or_Ambiguous()
    {
        // 0^0 and 0^(-1) -> leave structure (validator will flag later)
        Assert.IsType<BinaryExpr>(new BinaryExpr(BinaryOp.Pow, new ConstExpr(0), new ConstExpr(0)).Simplify());
        Assert.IsType<BinaryExpr>(new BinaryExpr(BinaryOp.Pow, new ConstExpr(0), new ConstExpr(-1)).Simplify());

        // Negative base with non-exact-integer exponent -> leave structure
        Assert.IsType<BinaryExpr>(new BinaryExpr(BinaryOp.Pow, new ConstExpr(-8), new ConstExpr(0.5)).Simplify());

        // Non-finite pow result (if any) -> leave structure
        var hugePow = new BinaryExpr(BinaryOp.Pow, new ConstExpr(1e308), new ConstExpr(2));
        Assert.IsType<BinaryExpr>(hugePow.Simplify());
    }

    // ---------- Idempotence & non-changes ----------

    [Fact]
    public void Simplify_Is_Idempotent()
    {
        Expr e = new BinaryExpr(
            BinaryOp.Add,
            new UnaryExpr(UnaryOp.Pos, new ConstExpr(0)),
            new BinaryExpr(BinaryOp.Mul, new ConstExpr(1), new ConstExpr(3))
        );

        var s1 = e.Simplify(new SimplifyOptions { FoldConstants = true, PositiveUnary = true, DoubleNegatives = true, NeutralElements = true });
        var s2 = s1.Simplify();
        Assert.Equal(s1, s2);
    }

    [Fact]
    public void Unchanged_Tree_Returns_Same_Instance()
    {
        // With all options disabled, nothing should change; the same node is returned
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = false, DoubleNegatives = false, NeutralElements = false };
        var e = new BinaryExpr(BinaryOp.Add, new ConstExpr(1), new ConstExpr(2));

        var s = e.Simplify(opt);
        Assert.Same(e, s);
    }
}
