using System;
using MathForge;
using Xunit;

namespace MathForge.Tests.Expressions;

public class UnaryExprTests
{
    [Fact]
    public void Ctor_Throws_On_Null_Arg()
    {
        Assert.Throws<ArgumentNullException>(() => new UnaryExpr(UnaryExprOp.Neg, arg: null!));
    }

    [Fact]
    public void Stores_Op_And_Arg()
    {
        var inner = new ConstExpr(1.0);
        var u = new UnaryExpr(UnaryExprOp.Neg, inner);

        Assert.Equal(UnaryExprOp.Neg, u.Op);
        Assert.Same(inner, u.Arg);
    }

    [Fact]
    public void Structural_Equality_For_UnaryExpr()
    {
        var a1 = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(5.0));
        var a2 = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(5.0));
        var b = new UnaryExpr(UnaryExprOp.Pos, new ConstExpr(5.0));
        var c = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(6.0));

        Assert.Equal(a1, a2);
        Assert.NotEqual(a1, b);
        Assert.NotEqual(a1, c);
    }

    [Fact]
    public void With_Clone_Preserves_Equality_When_Unchanged()
    {
        var u1 = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(2.0));
        var u2 = u1 with { }; // clone with no changes
        Assert.Equal(u1, u2);
    }
}
