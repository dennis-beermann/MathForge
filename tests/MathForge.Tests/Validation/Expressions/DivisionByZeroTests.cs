using System;
using System.Linq;
using System.Reflection;
using MathForge;
using Xunit;

namespace MathForge.Tests.Validation.Expressions;

public class DivisionByZeroTests
{
    [Fact]
    public void No_Issues_For_Safe_Division()
    {
        Expr expr = new BinaryExpr(BinaryExprOp.Div, new ConstExpr(1), new ConstExpr(2));
        var v = ExprValidators.WellDef();
        var issues = v.Validate(expr);

        Assert.Empty(issues);
    }

    [Fact]
    public void Flags_Literal_Division_By_Zero_At_Root()
    {
        Expr expr = new BinaryExpr(BinaryExprOp.Div, new ConstExpr(1), new ConstExpr(0));
        var v = ExprValidators.WellDef();
        var issues = v.Validate(expr);

        Assert.Single(issues);
        var i = issues[0];
        Assert.Equal("Division by zero.", i.Message);
        Assert.True(i.Path.Count == 0); // root
    }

    [Fact]
    public void Flags_Negative_Zero_As_Zero()
    {
        double negZero = BitConverter.Int64BitsToDouble(unchecked((long)0x8000_0000_0000_0000));
        Expr expr = new BinaryExpr(BinaryExprOp.Div, new ConstExpr(1), new ConstExpr(negZero));
        var v = ExprValidators.WellDef();
        var issues = v.Validate(expr);

        Assert.Single(issues);
    }

    [Fact]
    public void Does_Not_Flag_NonLiteral_Zero_Denominator()
    {
        // 1 / (2 - 2) → not a literal zero; the validator is static (no folding), so no issue.
        Expr denom = new BinaryExpr(BinaryExprOp.Sub, new ConstExpr(2), new ConstExpr(2));
        Expr expr = new BinaryExpr(BinaryExprOp.Div, new ConstExpr(1), denom);
        var v = ExprValidators.WellDef();
        var issues = v.Validate(expr);

        Assert.Empty(issues);
    }

    [Fact]
    public void Reports_Correct_Path_For_Nested_Issue()
    {
        // Structure: Add( Mul(2,3), Pos( Div(4,0) ) )
        Expr nested = new BinaryExpr(
            BinaryExprOp.Add,
            new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2), new ConstExpr(3)),
            new UnaryExpr(UnaryExprOp.Pos, new BinaryExpr(BinaryExprOp.Div, new ConstExpr(4), new ConstExpr(0)))
        );

        var v = ExprValidators.WellDef();
        var issues = v.Validate(nested);

        var i = Assert.Single(issues);
        Assert.True(i.Path.SequenceEqual(new[] { 1, 0 }));
    }

    [Fact]
    public void Multiple_Issues_Are_All_Reported_With_Paths()
    {
        // Add( Div(1,0), Div(2,0) ) → paths [0] and [1]
        Expr expr = new BinaryExpr(
            BinaryExprOp.Add,
            new BinaryExpr(BinaryExprOp.Div, new ConstExpr(1), new ConstExpr(0)),
            new BinaryExpr(BinaryExprOp.Div, new ConstExpr(2), new ConstExpr(0))
        );

        var v = ExprValidators.WellDef();
        var issues = v.Validate(expr);

        Assert.Equal(2, issues.Count);
        Assert.Contains(issues, i => i.Path.SequenceEqual(new[] { 0 }));
        Assert.Contains(issues, i => i.Path.SequenceEqual(new[] { 1 }));
    }
}
