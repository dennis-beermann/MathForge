using System;
using MathForge;
using Xunit;

namespace MathForge.Tests.Simplify.Expressions;

public class SimplifYContPwlExprTests
{
    [Fact]
    public void Simplify_Pwl_WithConstantArg_FoldsToConst_Interior()
    {
        // f(x): (0,0) - (1,2) - (3,2)
        var pwl = ContPwlExpr.Create(
            arg: new ConstExpr(0.5),                // inside first segment
            nodes: new[] { 0.0, 1.0, 3.0 },
            values: new[] { 0.0, 2.0, 2.0 },
            extrapolation: ContPwlExpr.ExtrapolationMode.Constant
        );

        var simplified = pwl.SimplifyExpr(); // uses Simplifier.VisitSimplify

        var c = Assert.IsType<ConstExpr>(simplified);
        Assert.Equal(1.0, c.Value, 12); // linear interp: 0.5 * 2.0 = 1.0
    }

    [Theory]
    [InlineData(-1.0, 0.0)] // constant extrapolation clamps to left value
    [InlineData( 4.0, 2.0)] // clamps to right value
    public void Simplify_Pwl_WithConstantArg_ClampsOutsideDomain(double x, double expected)
    {
        var pwl = ContPwlExpr.Create(
            arg: new ConstExpr(x),
            nodes: new[] { 0.0, 1.0, 3.0 },
            values: new[] { 0.0, 2.0, 2.0 },
            extrapolation: ContPwlExpr.ExtrapolationMode.Constant
        );

        var simplified = pwl.SimplifyExpr();

        var c = Assert.IsType<ConstExpr>(simplified);
        Assert.Equal(expected, c.Value, 12);
    }

    [Theory]
    [InlineData(-1.0, -2.0)] // linear: extend left with slope 2: y = 0 + 2*(x-0) = -2
    [InlineData( 4.0,  2.0)] // linear: extend right with slope 0: y stays 2
    public void Simplify_Pwl_WithConstantArg_LinearExtensionOutsideDomain(double x, double expected)
    {
        var pwl = ContPwlExpr.Create(
            arg: new ConstExpr(x),
            nodes: new[] { 0.0, 1.0, 3.0 },
            values: new[] { 0.0, 2.0, 2.0 },
            extrapolation: ContPwlExpr.ExtrapolationMode.Linear
        );

        var simplified = pwl.SimplifyExpr();

        var c = Assert.IsType<ConstExpr>(simplified);
        Assert.Equal(expected, c.Value, 12);
    }

    [Fact]
    public void Simplify_Pwl_WithNonConstantArg_IsNoOpOnNode()
    {
        var arg = new UnaryExpr(UnaryExprOp.Neg, new SymbExpr("x"));
        var pwl = ContPwlExpr.Create(
            arg: arg,
            nodes: new[] { 0.0, 1.0, 2.0 },
            values: new[] { 0.0, 1.0, 2.0 },
            extrapolation: ContPwlExpr.ExtrapolationMode.Constant
        );

        var simplified = pwl.SimplifyExpr();

        // Since DummyExpr doesn't simplify and Arg is the same instance,
        // the PWL node should be returned unchanged.
        Assert.Same(pwl, simplified);
    }

    [Fact]
    public void Simplify_Pwl_RespectsFoldConstantsOption()
    {
        var pwl = ContPwlExpr.Create(
            arg: new ConstExpr(0.5),
            nodes: new[] { 0.0, 1.0 },
            values: new[] { 0.0, 2.0 },
            extrapolation: ContPwlExpr.ExtrapolationMode.Constant
        );

        var opt = new SimplifyOptions { FoldConstants = false }; // your type supports this flag
        var simplified = pwl.SimplifyExpr(opt);

        // No folding -> still a PWL node
        Assert.IsType<ContPwlExpr>(simplified);
    }
}
