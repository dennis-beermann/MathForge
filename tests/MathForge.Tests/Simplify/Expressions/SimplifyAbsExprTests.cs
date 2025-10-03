using System;
using MathForge;
using Xunit;

namespace MathForge.Tests.Simplify.Expressions;

public class SimplifyAbsExprTests
{
    [Fact]
    public void Simplify_Abs_Constant_Folds()
    {
        var abs = new AbsExpr(new ConstExpr(-3.0));
        var s   = abs.SimplifyExpr(); // uses your Simplifier
        var c   = Assert.IsType<ConstExpr>(s);
        Assert.Equal(3.0, c.Value, 12);
    }

    [Fact]
    public void Simplify_Abs_OfNeg_StripsNeg()
    {
        var abs = new AbsExpr(new UnaryExpr(UnaryExprOp.Neg, new SymbExpr("x")));
        var s   = abs.SimplifyExpr();
        var a   = Assert.IsType<AbsExpr>(s);
        Assert.IsType<SymbExpr>(a.Arg);
    }

    [Fact]
    public void Simplify_Abs_OfAbs_Idempotent()
    {
        var inner = new AbsExpr(new SymbExpr("x"));
        var s     = new AbsExpr(inner).SimplifyExpr();
        Assert.Same(inner, s);
    }
}
