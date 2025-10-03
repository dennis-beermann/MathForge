using System;
using System.Linq;
using MathForge;
using Xunit;

namespace MathForge.Tests.Simplify.Expressions;

public class SimplifyBinaryExprTests
{
    [Fact]
    public void Binary_Folds_Constants_When_Result_Is_Finite()
    {
        Assert.Equal(new ConstExpr(5), new BinaryExpr(BinaryExprOp.Add, new ConstExpr(2), new ConstExpr(3)).SimplifyExpr());
        Assert.Equal(new ConstExpr(-1), new BinaryExpr(BinaryExprOp.Sub, new ConstExpr(2), new ConstExpr(3)).SimplifyExpr());
        Assert.Equal(new ConstExpr(6), new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2), new ConstExpr(3)).SimplifyExpr());
        Assert.Equal(new ConstExpr(3), new BinaryExpr(BinaryExprOp.Div, new ConstExpr(6), new ConstExpr(2)).SimplifyExpr());
    }

    [Fact]
    public void Binary_Does_Not_Fold_When_Result_Is_NonFinite()
    {
        // overflow: Max + Max -> Infinity -> keep as BinaryExpr
        var addOverflow = new BinaryExpr(BinaryExprOp.Add, new ConstExpr(double.MaxValue), new ConstExpr(double.MaxValue));
        Assert.IsType<BinaryExpr>(addOverflow.SimplifyExpr());

        // 1 / 0 -> Infinity -> keep as BinaryExpr
        var divByZero = new BinaryExpr(BinaryExprOp.Div, new ConstExpr(1), new ConstExpr(0));
        Assert.IsType<BinaryExpr>(divByZero.SimplifyExpr());
    }

    [Fact]
    public void Neutral_Elements_Are_Off_By_Default()
    {
        // With defaults, x+0 should NOT simplify (NeutralElements=false)
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = false, DoubleNegatives = false, NeutralElements = false };
        var x   = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(3)); // non-const when folding disabled
        var expr = new BinaryExpr(BinaryExprOp.Add, x, new ConstExpr(0));

        var simplified = expr.SimplifyExpr(opt);
        Assert.Same(expr, simplified); // unchanged node
    }

    [Fact]
    public void Neutral_Elements_Simplify_When_Enabled()
    {
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = false, DoubleNegatives = false, NeutralElements = true };
        var x   = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(3)); // keep as structural
        Assert.Same(x, new BinaryExpr(BinaryExprOp.Add, x, new ConstExpr(0)).SimplifyExpr(opt)); // x+0 -> x
        Assert.Same(x, new BinaryExpr(BinaryExprOp.Sub, x, new ConstExpr(0)).SimplifyExpr(opt)); // x-0 -> x
        Assert.Same(x, new BinaryExpr(BinaryExprOp.Mul, x, new ConstExpr(1)).SimplifyExpr(opt)); // x*1 -> x
        Assert.Same(x, new BinaryExpr(BinaryExprOp.Div, x, new ConstExpr(1)).SimplifyExpr(opt)); // x/1 -> x
        Assert.Same(x, new BinaryExpr(BinaryExprOp.Pow, x, new ConstExpr(1)).SimplifyExpr(opt)); // x^1 -> x
    }

    [Fact]
    public void Pow_Folds_For_Safe_Cases()
    {
        Assert.Equal(new ConstExpr(8),   new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(2),  new ConstExpr(3)).SimplifyExpr());
        Assert.Equal(new ConstExpr(0),   new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(0),  new ConstExpr(5)).SimplifyExpr());
        Assert.Equal(new ConstExpr(-512),new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(-8), new ConstExpr(3)).SimplifyExpr());
        Assert.Equal(new ConstExpr(64),  new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(-8), new ConstExpr(2)).SimplifyExpr());
    }

    [Fact]
    public void Pow_Does_Not_Fold_For_Undefined_Or_Ambiguous()
    {
        // 0^0 and 0^(-1) -> leave structure (validator will flag later)
        Assert.IsType<BinaryExpr>(new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(0), new ConstExpr(0)).SimplifyExpr());
        Assert.IsType<BinaryExpr>(new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(0), new ConstExpr(-1)).SimplifyExpr());

        // Negative base with non-exact-integer exponent -> leave structure
        Assert.IsType<BinaryExpr>(new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(-8), new ConstExpr(0.5)).SimplifyExpr());

        // Non-finite pow result (if any) -> leave structure
        var hugePow = new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(1e308), new ConstExpr(2));
        Assert.IsType<BinaryExpr>(hugePow.SimplifyExpr());
    }

    [Fact]
    public void Simplify_Is_Idempotent()
    {
        Expr e = new BinaryExpr(
            BinaryExprOp.Add,
            new UnaryExpr(UnaryExprOp.Pos, new ConstExpr(0)),
            new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(1), new ConstExpr(3))
        );

        var s1 = e.SimplifyExpr(new SimplifyOptions { FoldConstants = true, PositiveUnary = true, DoubleNegatives = true, NeutralElements = true });
        var s2 = s1.SimplifyExpr();
        Assert.Equal(s1, s2);
    }

    [Fact]
    public void Unchanged_Tree_Returns_Same_Instance()
    {
        // With all options disabled, nothing should change; the same node is returned
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = false, DoubleNegatives = false, NeutralElements = false };
        var e = new BinaryExpr(BinaryExprOp.Add, new ConstExpr(1), new ConstExpr(2));

        var s = e.SimplifyExpr(opt);
        Assert.Same(e, s);
    }
}
