using System;
using MathForge;
using Xunit;

namespace MathForge.Tests.Predicates;

public class CmpPredTests
{
    [Fact]
    public void Properties_AreAssigned()
    {
        var left = new SymbExpr("x");
        var right = new SymbExpr("y");
        var op = (CmpOp)0;

        var p = new CmpPred(left, op, right);

        Assert.Same(left, p.Left);
        Assert.Equal(op, p.Op);
        Assert.Same(right, p.Right);
    }

    [Fact]
    public void ToString_ContainsAllParts()
    {
        var p = new CmpPred(new SymbExpr("x"), (CmpOp)0, new SymbExpr("3"));
        var s = p.ToString();
        Assert.StartsWith("(", s);
        Assert.EndsWith(")", s);
        Assert.Contains("x", s);
        Assert.Contains("3", s);
        Assert.Contains(((CmpOp)0).ToString(), s);
    }

    [Fact]
    public void RecordEquality_SameComponents_SameInstances_AreEqual()
    {
        var left = new SymbExpr("x");
        var right = new SymbExpr("y");
        var op = (CmpOp)0;

        var p1 = new CmpPred(left, op, right);
        var p2 = new CmpPred(left, op, right);

        Assert.True(p1 == p2);
        Assert.True(p1.Equals(p2));
        Assert.Equal(p1.GetHashCode(), p2.GetHashCode());
    }

    [Fact]
    public void RecordEquality_DifferentInstances_SameNames_AreEqual()
    {
        // value semantics of records -> equal since names match
        var p1 = new CmpPred(new SymbExpr("x"), (CmpOp)0, new SymbExpr("y"));
        var p2 = new CmpPred(new SymbExpr("x"), (CmpOp)0, new SymbExpr("y"));

        Assert.NotSame(p1.Left, p2.Left);
        Assert.NotSame(p1.Right, p2.Right);
        Assert.True(p1 == p2);
    }

    [Fact]
    public void RecordInequality_DifferentLeftName_NotEqual()
    {
        var p1 = new CmpPred(new SymbExpr("x"), (CmpOp)0, new SymbExpr("y"));
        var p2 = new CmpPred(new SymbExpr("z"), (CmpOp)0, new SymbExpr("y"));

        Assert.False(p1 == p2);
        Assert.NotEqual(p1, p2);
    }

    [Fact]
    public void RecordInequality_DifferentRightName_NotEqual()
    {
        var p1 = new CmpPred(new SymbExpr("x"), (CmpOp)0, new SymbExpr("y"));
        var p2 = new CmpPred(new SymbExpr("x"), (CmpOp)0, new SymbExpr("w"));

        Assert.False(p1 == p2);
    }

    [Fact]
    public void RecordInequality_DifferentOperator_NotEqual()
    {
        var p1 = new CmpPred(new SymbExpr("x"), (CmpOp)0, new SymbExpr("y"));
        var p2 = new CmpPred(new SymbExpr("x"), (CmpOp)1, new SymbExpr("y")); // use any distinct enum value

        Assert.False(p1 == p2);
        Assert.NotEqual(p1, p2);
    }

    [Fact]
    public void Ctor_NullGuards()
    {
        Assert.Throws<ArgumentNullException>(() => new CmpPred(null!, (CmpOp)0, new SymbExpr("y")));
        Assert.Throws<ArgumentNullException>(() => new CmpPred(new SymbExpr("x"), (CmpOp)0, null!));
    }
}
