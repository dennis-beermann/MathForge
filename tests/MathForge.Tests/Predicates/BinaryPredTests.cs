using System;
using System.Linq;
using Xunit;
using MathForge;

namespace MathForge.Tests.Predicates;

file sealed record class BoolPred(bool Value) : Pred;

public sealed class BinaryPredTests
{
    [Fact]
    public void Ctor_Sets_All_Properties()
    {
        var ops = Enum.GetValues(typeof(BinaryPredOp)).Cast<BinaryPredOp>().ToArray();
        var op = ops.First();

        var left  = new BoolPred(true);
        var right = new BoolPred(false);

        var p = new BinaryPred(op, left, right);

        Assert.Equal(op, p.Op);      // Op set by ctor. (see BinaryPred.cs)
        Assert.Same(left, p.Left);   // Left set and not null. (see BinaryPred.cs)
        Assert.Same(right, p.Right); // Right set and not null. (see BinaryPred.cs)
    }

    [Fact]
    public void Ctor_NullLeft_Throws_With_ParamName()
    {
        var op = Enum.GetValues(typeof(BinaryPredOp)).Cast<BinaryPredOp>().First();
        var ex = Assert.Throws<ArgumentNullException>(() => new BinaryPred(op, left: null!, right: new BoolPred(true)));
        Assert.Equal("left", ex.ParamName); // nameof(left) in ctor. (see BinaryPred.cs)
    }

    [Fact]
    public void Ctor_NullRight_Throws_With_ParamName()
    {
        var op = Enum.GetValues(typeof(BinaryPredOp)).Cast<BinaryPredOp>().First();
        var ex = Assert.Throws<ArgumentNullException>(() => new BinaryPred(op, left: new BoolPred(true), right: null!));
        Assert.Equal("right", ex.ParamName); // nameof(right) in ctor. (see BinaryPred.cs)
    }

    [Fact]
    public void Record_Equality_Is_Structural()
    {
        var ops = Enum.GetValues(typeof(BinaryPredOp)).Cast<BinaryPredOp>().ToArray();
        var op1 = ops[0];
        var op2 = ops.Length > 1 ? ops[1] : ops[0]; // handle single-op enums gracefully

        var l  = new BoolPred(true);
        var r1 = new BoolPred(false);
        var r2 = new BoolPred(true);

        var a = new BinaryPred(op1, l, r1);
        var b = new BinaryPred(op1, l, r1);
        var c = new BinaryPred(op2, l, r1); // different op (if available)
        var d = new BinaryPred(op1, r1, l); // swapped
        var e = new BinaryPred(op1, l, r2); // different right

        Assert.Equal(a, b);
        if (ops.Length > 1) Assert.NotEqual(a, c);
        Assert.NotEqual(a, d);
        Assert.NotEqual(a, e);
    }

    [Fact]
    public void With_Expression_Updates_Individually()
    {
        var ops = Enum.GetValues(typeof(BinaryPredOp)).Cast<BinaryPredOp>().ToArray();
        var op = ops[0];

        var p1 = new BinaryPred(op, new BoolPred(true), new BoolPred(false));

        var newOp    = ops.Length > 1 ? ops[1] : op;
        var newLeft  = new BoolPred(false);
        var newRight = new BoolPred(true);

        var p2 = p1 with { Op = newOp };
        var p3 = p1 with { Left = newLeft };
        var p4 = p1 with { Right = newRight };

        Assert.NotSame(p1, p2);
        Assert.NotSame(p1, p3);
        Assert.NotSame(p1, p4);
        Assert.Equal(newOp, p2.Op);
        Assert.Equal(newLeft, (p3.Left as BoolPred));
        Assert.Equal(newRight, (p4.Right as BoolPred));
    }
}
