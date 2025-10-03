using System;
using System.Collections.Generic;
using MathForge;
using Xunit;

namespace MathForge.Tests.Expressions;

public class ContPwlExprTests
{
    private static ContPwlExpr MakeDefault(IReadOnlyList<double> nodes, IReadOnlyList<double> values,
        ContPwlExpr.ExtrapolationMode mode = ContPwlExpr.ExtrapolationMode.Constant, double eps = 1e-12)
    {
        return ContPwlExpr.Create(new ConstExpr(0), nodes, values, mode, eps);
    }

    [Fact]
    public void Create_ValidInputs_SetsPropertiesAndSlopes()
    {
        var nodes = new[] { 0.0, 1.0, 3.0 };
        var values = new[] { 0.0, 2.0, 2.0 };

        var e = MakeDefault(nodes, values, ContPwlExpr.ExtrapolationMode.Constant);

        Assert.Equal(nodes, e.Nodes);
        Assert.Equal(values, e.Values);
        Assert.Equal(0.0, e.XMin);
        Assert.Equal(3.0, e.XMax);

        // slopes: [ (2-0)/(1-0)=2 , (2-2)/(3-1)=0 ]
        Assert.Collection(e.Slopes,
            s0 => Assert.Equal(2.0, s0, 12),
            s1 => Assert.Equal(0.0, s1, 12));
    }

    [Fact]
    public void Create_CopiesInputArrays_ReadOnlyAndImmutable()
    {
        var nodes = new List<double> { 0.0, 1.0, 2.0 };
        var values = new List<double> { 0.0, 1.0, 2.0 };

        var e = MakeDefault(nodes, values);

        // mutate original lists after creation
        nodes[1] = 123.0;
        values[1] = 456.0;

        // instance should be unaffected
        Assert.Equal(new[] { 0.0, 1.0, 2.0 }, e.Nodes);
        Assert.Equal(new[] { 0.0, 1.0, 2.0 }, e.Values);
    }

    [Fact]
    public void Create_LessThanTwoNodes_Throws()
    {
        var nodes = new[] { 0.0 };
        var values = new[] { 0.0 };
        Assert.Throws<ArgumentException>(() => MakeDefault(nodes, values));
    }

    [Fact]
    public void Create_MismatchCounts_Throws()
    {
        var nodes = new[] { 0.0, 1.0, 2.0 };
        var values = new[] { 0.0, 1.0 };
        Assert.Throws<ArgumentException>(() => MakeDefault(nodes, values));
    }

    [Fact]
    public void Create_EpsNonPositive_Throws()
    {
        var nodes = new[] { 0.0, 1.0 };
        var values = new[] { 0.0, 1.0 };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ContPwlExpr.Create(new ConstExpr(0), nodes, values, ContPwlExpr.ExtrapolationMode.Constant, 0.0));
    }

    [Fact]
    public void Create_NodesNotStrictlyIncreasing_Throws()
    {
        var nodes = new[] { 0.0, 0.0, 1.0 }; // not strictly increasing
        var values = new[] { 0.0, 1.0, 2.0 };
        Assert.Throws<ArgumentException>(() => MakeDefault(nodes, values));
    }

    [Fact]
    public void Create_NonFinite_Throws()
    {
        var nodes = new[] { 0.0, double.NaN, 2.0 };
        var values = new[] { 0.0, 1.0, 2.0 };
        Assert.Throws<ArgumentException>(() => MakeDefault(nodes, values));
    }

    [Theory]
    [InlineData(0.0, 0.0)]  // at left node
    [InlineData(0.5, 1.0)]  // interior of first segment, slope 2
    [InlineData(1.0, 2.0)]  // middle node
    [InlineData(2.0, 2.0)]  // interior of flat segment
    [InlineData(3.0, 2.0)]  // right node
    public void Evaluate_InteriorAndNodes_Correct(double x, double expected)
    {
        var nodes = new[] { 0.0, 1.0, 3.0 };
        var values = new[] { 0.0, 2.0, 2.0 };
        var e = MakeDefault(nodes, values, ContPwlExpr.ExtrapolationMode.Constant);
        Assert.Equal(expected, e.Evaluate(x), 12);
    }

    [Theory]
    [InlineData(-1.0, 0.0)] // clamp to left value
    [InlineData(4.0, 2.0)] // clamp to right value
    public void Evaluate_ConstantExtrapolation_Clamps(double x, double expected)
    {
        var nodes = new[] { 0.0, 1.0, 3.0 };
        var values = new[] { 0.0, 2.0, 2.0 };
        var e = MakeDefault(nodes, values, ContPwlExpr.ExtrapolationMode.Constant);
        Assert.Equal(expected, e.Evaluate(x), 12);
    }

    [Theory]
    [InlineData(-1.0, -2.0)] // extend left with slope 2: y(0)+2*(x-0)
    [InlineData(4.0, 2.0)] // extend right with slope 0: still 2
    public void Evaluate_LinearExtrapolation_Extends(double x, double expected)
    {
        var nodes = new[] { 0.0, 1.0, 3.0 };
        var values = new[] { 0.0, 2.0, 2.0 };
        var e = MakeDefault(nodes, values, ContPwlExpr.ExtrapolationMode.Linear);
        Assert.Equal(expected, e.Evaluate(x), 12);
    }

    [Theory]
    [InlineData(-10.0, -1)]
    [InlineData(10.0, 2)]   // Nodes.Count - 1 = 2
    [InlineData(0.0, 0)]   // first segment
    [InlineData(0.7, 0)]   // still first segment
    [InlineData(1.0, 1)]   // exactly at node -> left segment index (1 with our LocateSegment convention)
    [InlineData(2.0, 1)]
    public void LocateSegment_Behavior(double x, int expectedIndex)
    {
        var nodes = new[] { 0.0, 1.0, 3.0 };
        var values = new[] { 0.0, 2.0, 2.0 };
        var e = MakeDefault(nodes, values);
        Assert.Equal(expectedIndex, e.LocateSegment(x));
    }

    [Fact]
    public void ToString_SmokeTest_NoExceptions()
    {
        var e = MakeDefault(new[] { 0.0, 1.0 }, new[] { 0.0, 2.0 });
        var s = e.ToString();
        Assert.False(string.IsNullOrWhiteSpace(s));
        Assert.Contains("cont_pwl", s);
    }
}
