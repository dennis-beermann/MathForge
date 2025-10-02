using System;
using System.Collections.Generic;
using MathForge;
using Xunit;

namespace MathForge.Tests.Expressions;

public class SymbExprTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void Ctor_Throws_On_NullOrWhitespace(string? bad)
    {
        Assert.Throws<ArgumentException>(() => new SymbExpr(bad!));
    }

    [Fact]
    public void Stores_Name_And_ToString_Matches()
    {
        var s = new SymbExpr("X1");
        Assert.Equal("X1", s.Name);
        Assert.Equal("X1", s.ToString());
    }

    [Fact]
    public void Polymorphism_SymbExpr_Is_Expr()
    {
        Expr e = new SymbExpr("X");
        Assert.IsType<SymbExpr>(e);
    }

    [Fact]
    public void Record_Value_Equality_By_Name()
    {
        var a = new SymbExpr("X");
        var b = new SymbExpr("X");
        var c = new SymbExpr("Y");

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual(a, c);
    }

    [Fact]
    public void With_Clone_Preserves_Equality_When_Unchanged()
    {
        var a = new SymbExpr("X");
        var b = a with { };
        Assert.Equal(a, b);
        Assert.NotSame(a, b);
    }

    [Fact]
    public void With_Can_Change_Name_Producing_Different_Symbol()
    {
        var a = new SymbExpr("X");
        var b = a with { Name = "Y" };

        Assert.NotEqual(a, b);
        Assert.Equal("Y", b.Name);
    }

    [Fact]
    public void Usable_As_Dictionary_Key_By_Value_Equality()
    {
        var dict = new Dictionary<SymbExpr, double>();
        var a1 = new SymbExpr("X");
        var a2 = new SymbExpr("X"); // equal by value

        dict[a1] = 5.0;
        Assert.True(dict.TryGetValue(a2, out var coeff));
        Assert.Equal(5.0, coeff);
    }
}
