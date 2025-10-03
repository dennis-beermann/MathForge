using System;
using System.Linq;
using Xunit;
using MathForge;

namespace MathForge.Tests.Predicates;

file sealed record class BoolPred(bool Value) : Pred;

public sealed class NotPredTests
{
    [Fact]
    public void Ctor_Sets_Arg()
    {
        var inner = new BoolPred(true);

        var p = new NotPred(inner);

        Assert.Same(inner, p.Arg); // NotPred.Arg exists and is init-only. (see NotPred.cs) 
    }

    [Fact]
    public void Ctor_Null_Arg_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => new NotPred(null!));
        Assert.Equal("arg", ex.ParamName); // nameof(arg) in ctor. (see NotPred.cs) 
    }

    [Fact]
    public void Equality_Is_Structural()
    {
        var a = new NotPred(new BoolPred(true));
        var b = new NotPred(new BoolPred(true));
        var c = new NotPred(new BoolPred(false));

        Assert.Equal(a, b);     // same inner value (true)
        Assert.NotEqual(a, c);  // different inner value (true vs false)
    }

    [Fact]
    public void With_Updates_Arg_Immutably()
    {
        var p1 = new NotPred(new BoolPred(true));
        var p2 = p1 with { Arg = new BoolPred(false) };

        Assert.NotSame(p1, p2);
        Assert.Equal(new BoolPred(true),  (p1.Arg as BoolPred));
        Assert.Equal(new BoolPred(false), (p2.Arg as BoolPred));
    }
}
