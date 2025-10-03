using System;
using MathForge;
using Xunit;

namespace MathForge.Tests.Predicates;

public sealed class ConstPredTests
{
    [Fact]
    public void Ctor_SetsValue_True()
    {
        var p = new ConstPred(true);
        Assert.True(p.Value);
    }

    [Fact]
    public void Ctor_SetsValue_False()
    {
        var p = new ConstPred(false);
        Assert.False(p.Value);
    }

    [Theory]
    [InlineData(true, "True")]
    [InlineData(false, "False")]
    public void ToString_ReturnsBoolString(bool val, string expected)
    {
        var p = new ConstPred(val);
        Assert.Equal(expected, p.ToString()); // uses Value.ToString()
    }

    [Fact]
    public void RecordEquality_SameValue_AreEqual()
    {
        var a = new ConstPred(true);
        var b = new ConstPred(true);

        Assert.True(a == b);
        Assert.True(a.Equals(b));
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void RecordInequality_DifferentValue_NotEqual()
    {
        var a = new ConstPred(true);
        var b = new ConstPred(false);

        Assert.False(a == b);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void PolymorphicUse_AsPred_Works()
    {
        Pred p = new ConstPred(true);
        Assert.IsType<ConstPred>(p);
        Assert.True(((ConstPred)p).Value);
    }

    [Fact]
    public void WithExpression_ClonesAndCanChangeValue()
    {
        var a = new ConstPred(true);
        var b = a with { Value = false };   // init-only property supports 'with' cloning

        Assert.True(a.Value);
        Assert.False(b.Value);
        Assert.False(a == b);
    }
}
