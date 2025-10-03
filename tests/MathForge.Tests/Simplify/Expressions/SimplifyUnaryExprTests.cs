using System;
using System.Linq;
using MathForge;
using Xunit;

namespace MathForge.Tests.Simplify.Expressions;

public class SimplifyUnaryExprTests
{

    [Fact]
    public void Unary_Folds_Constant_Pos_And_Neg()
    {
        // +(3) -> 3
        var pos = new UnaryExpr(UnaryExprOp.Pos, new ConstExpr(3));
        Assert.Equal(new ConstExpr(3), pos.SimplifyExpr());

        // -(5) -> -5
        var neg = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(5));
        Assert.Equal(new ConstExpr(-5), neg.SimplifyExpr());
    }

    [Fact]
    public void Unary_Pos_Removed_For_NonConstant_When_Enabled()
    {
        // With FoldConstants off, inner stays non-const; +x -> x
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = true, DoubleNegatives = false, NeutralElements = false };
        var inner = new BinaryExpr(BinaryExprOp.Add, new ConstExpr(1), new ConstExpr(2));
        var expr  = new UnaryExpr(UnaryExprOp.Pos, inner);

        var simplified = expr.SimplifyExpr(opt);
        Assert.Same(inner, simplified); // returns the same node
    }

    [Fact]
    public void Unary_Double_Negative_Removed_When_Enabled()
    {
        var opt = new SimplifyOptions { FoldConstants = false, PositiveUnary = false, DoubleNegatives = true, NeutralElements = false };
        var x   = new BinaryExpr(BinaryExprOp.Add, new ConstExpr(1), new ConstExpr(2)); // kept as non-const
        var expr = new UnaryExpr(UnaryExprOp.Neg, new UnaryExpr(UnaryExprOp.Neg, x));

        var simplified = expr.SimplifyExpr(opt);
        Assert.Same(x, simplified);
    }
}
