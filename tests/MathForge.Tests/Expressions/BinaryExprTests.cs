using System;
using MathForge;
using Xunit;

namespace MathForge.Tests.Expressions;

public class BinaryExprTests
{
    [Fact]
    public void Ctor_Throws_On_Null_Left()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new BinaryExpr(BinaryExprOp.Add, left: null!, right: new ConstExpr(1.0)));
    }

    [Fact]
    public void Ctor_Throws_On_Null_Right()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new BinaryExpr(BinaryExprOp.Add, left: new ConstExpr(1.0), right: null!));
    }

    [Fact]
    public void Stores_Op_And_Operands()
    {
        var l = new ConstExpr(2.0);
        var r = new ConstExpr(3.0);
        var e = new BinaryExpr(BinaryExprOp.Add, l, r);

        Assert.Equal(BinaryExprOp.Add, e.Op);
        Assert.Same(l, e.Left);
        Assert.Same(r, e.Right);
    }

    [Fact]
    public void Structural_Equality_Same_Structure()
    {
        var e1 = new BinaryExpr(BinaryExprOp.Add, new ConstExpr(2.0), new ConstExpr(3.0));
        var e2 = new BinaryExpr(BinaryExprOp.Add, new ConstExpr(2.0), new ConstExpr(3.0));

        Assert.Equal(e1, e2);
        Assert.Equal(e1.GetHashCode(), e2.GetHashCode());
    }

    [Fact]
    public void Structural_Equality_Order_Sensitive()
    {
        var e1 = new BinaryExpr(BinaryExprOp.Sub, new ConstExpr(5.0), new ConstExpr(1.0));
        var e2 = new BinaryExpr(BinaryExprOp.Sub, new ConstExpr(1.0), new ConstExpr(5.0));

        Assert.NotEqual(e1, e2);
    }

    [Fact]
    public void Structural_Equality_Diff_Op_Not_Equal()
    {
        var add = new BinaryExpr(BinaryExprOp.Add, new ConstExpr(2.0), new ConstExpr(3.0));
        var mul = new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2.0), new ConstExpr(3.0));
        Assert.NotEqual(add, mul);
    }

    [Fact]
    public void Nested_Expressions_Equality()
    {
        var left1 = new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2.0), new ConstExpr(3.0));
        var right1 = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(4.0));
        var e1 = new BinaryExpr(BinaryExprOp.Add, left1, right1);

        var left2 = new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2.0), new ConstExpr(3.0));
        var right2 = new UnaryExpr(UnaryExprOp.Neg, new ConstExpr(4.0));
        var e2 = new BinaryExpr(BinaryExprOp.Add, left2, right2);

        Assert.Equal(e1, e2);
    }
}
