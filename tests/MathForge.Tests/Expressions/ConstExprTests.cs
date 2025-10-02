using System;
using System.Globalization;
using MathForge;
using Xunit;

namespace MathForge.Tests.Expressions;

public class ConstExprTests
{
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Ctor_Throws_On_NaN_Or_Infinity(double bad)
    {
        Assert.Throws<ArgumentException>(() => new ConstExpr(bad));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(-3.5)]
    [InlineData(123456.789)]
    public void Stores_Value_And_ToString_Is_Parsable(double v)
    {
        var c = new ConstExpr(v);
        Assert.Equal(v, c.Value);

        // ToString() uses current culture in your implementation.
        var s = c.ToString();
        Assert.False(string.IsNullOrWhiteSpace(s));
        Assert.True(double.TryParse(
            s,
            NumberStyles.Float | NumberStyles.AllowThousands,
            CultureInfo.CurrentCulture,
            out var parsed));

        // Allow tiny formatting differences
        Assert.InRange(Math.Abs(parsed - v), 0, 1e-9);
    }

    [Fact]
    public void Structural_Equality_Works_For_Constants()
    {
        var a = new ConstExpr(2.0);
        var b = new ConstExpr(2.0);
        var c = new ConstExpr(3.0);

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual(a, c);
    }
}
