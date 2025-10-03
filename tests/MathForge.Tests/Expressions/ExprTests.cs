// ExprTests.cs
using System;
using Xunit;
using MathForge;
using Xunit.Sdk;

namespace MathForge.Tests.Expressions;

    public class ExprTests
{
    // ---------- Implicit conversions ----------
    [Fact]
    public void Implicit_FromDouble_ProducesConstExpr()
    {
        Expr e = 3.25;
        Assert.IsType<ConstExpr>(e);
        Assert.True(e is ConstExpr { Value: 3.25 });
    }

    [Fact]
    public void Implicit_FromInt_ProducesConstExpr()
    {
        Expr e = 7;
        Assert.IsType<ConstExpr>(e);
        Assert.True(e is ConstExpr { Value: 7.0 });
    }

    [Fact]
    public void Implicit_FromFloat_ProducesConstExpr()
    {
        float f = 1.5f;
        Expr e = f;
        Assert.IsType<ConstExpr>(e);
        Assert.True(e is ConstExpr { Value: 1.5 });
    }

    [Fact]
    public void Implicit_FromNaN_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            Expr _ = double.NaN; // new ConstExpr(NaN) under the hood
        });
    }

    [Theory]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Implicit_FromInfinity_Throws(double inf)
    {
        Assert.Throws<ArgumentException>(() =>
        {
            Expr _ = inf; // new ConstExpr(±∞)
        });
    }

    // ---------- Unary operators ----------
    [Fact]
    public void UnaryPlus_CreatesUnaryPos()
    {
        Expr arg = 2.0;
        Expr e = +arg;

        Assert.IsType<UnaryExpr>(e);
        Assert.True(e is UnaryExpr { Op: UnaryExprOp.Pos, Arg: var a } && ReferenceEquals(a, arg));
    }

    [Fact]
    public void UnaryMinus_CreatesUnaryNeg()
    {
        Expr arg = 2.0;
        Expr e = -arg;

        Assert.IsType<UnaryExpr>(e);
        Assert.True(e is UnaryExpr { Op: UnaryExprOp.Neg, Arg: var a } && ReferenceEquals(a, arg));
    }

    // ---------- Binary operators ----------
    [Fact]
    public void Addition_BuildsBinaryAdd_WithMixedImplicitOperands()
    {
        Expr left = 1.0;
        Expr right = 2; // int → ConstExpr
        Expr sum = left + right;

        var be = Assert.IsType<BinaryExpr>(sum);
        Assert.Equal(BinaryExprOp.Add, be.Op);

        var sumLeft = Assert.IsType<ConstExpr>(be.Left);
        var sumRight = Assert.IsType<ConstExpr>(be.Right);
        Assert.Equal(1.0, sumLeft.Value);
        Assert.Equal(2.0, sumRight.Value);
    }

    [Fact]
    public void Subtraction_BuildsBinarySub()
    {
        Expr a = 10.0;
        Expr b = 3.0;
        Expr diff = a - b;

        var be = Assert.IsType<BinaryExpr>(diff);
        Assert.Equal(BinaryExprOp.Sub, be.Op);

        var diffLeft = Assert.IsType<ConstExpr>(be.Left);
        var diffRight = Assert.IsType<ConstExpr>(be.Right);
        Assert.Equal(10.0, diffLeft.Value);
        Assert.Equal(3.0, diffRight.Value);
    }

    [Fact]
    public void Multiplication_BuildsBinaryMul()
    {
        Expr a = 4.0;
        Expr b = 5.0;
        Expr prod = a * b;

        var be = Assert.IsType<BinaryExpr>(prod);
        Assert.Equal(BinaryExprOp.Mul, be.Op);

        var prodLeft = Assert.IsType<ConstExpr>(be.Left);
        var prodRight = Assert.IsType<ConstExpr>(be.Right);
        Assert.Equal(4.0, prodLeft.Value);
        Assert.Equal(5.0, prodRight.Value);
    }

    [Fact]
    public void Division_BuildsBinaryDiv()
    {
        Expr a = 8.0;
        Expr b = 2.0;
        Expr quot = a / b;

        var be = Assert.IsType<BinaryExpr>(quot);
        Assert.Equal(BinaryExprOp.Div, be.Op);

        var quotLeft = Assert.IsType<ConstExpr>(be.Left);
        var quotRight = Assert.IsType<ConstExpr>(be.Right);
        Assert.Equal(8.0, quotLeft.Value);
        Assert.Equal(2.0, quotRight.Value);
    }

    [Fact]
    public void Power_OperatorCaret_BuildsBinaryPow()
    {
        Expr x = 2.0;
        Expr pow = x ^ 3; 

        var be = Assert.IsType<BinaryExpr>(pow);
        Assert.Equal(BinaryExprOp.Pow, be.Op);

        var powLeft = Assert.IsType<ConstExpr>(be.Left);
        var powRight = Assert.IsType<ConstExpr>(be.Right);
        Assert.Equal(2.0, powLeft.Value);
        Assert.Equal(3.0, powRight.Value);
    }

    // ---------- Structural equality (records) ----------
    [Fact]
    public void ConstExpr_StructuralEquality_Works()
    {
        var a = new ConstExpr(3.0);
        var b = new ConstExpr(3.0);
        var c = new ConstExpr(4.0);

        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
    }

    [Fact]
    public void BinaryExpr_StructuralEquality_Works()
    {
        Expr e1 = (1.0 + 2.0) * 5.0; // ((1 + 2) * 5)
        Expr e2 = (1 + 2) * 5;       // same structure/values

        Assert.Equal(e1, e2);        // record-based value equality
    }
}
