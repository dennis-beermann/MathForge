using System.Linq;
using MathForge;
using Xunit;

namespace MathForge.Tests.Validation.Expressions;

public class PowerDomainTests
{
    [Fact]
    public void Zero_To_Zero_Is_Issue()
    {
        var expr = new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(0), new ConstExpr(0));
        var issues = ExprValidators.WellDef().Validate(expr);

        var i = Assert.Single(issues);
        Assert.Equal(WellDefExprIssueKind.PowerZeroToNonPositive, i.Kind);
    }

    [Fact]
    public void Zero_To_Negative_Is_Issue()
    {
        var expr = new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(0), new ConstExpr(-1));
        var issues = ExprValidators.WellDef().Validate(expr);

        var i = Assert.Single(issues);
        Assert.Equal(WellDefExprIssueKind.PowerZeroToNonPositive, i.Kind);
    }

    [Fact]
    public void Negative_Base_NonInteger_Exponent_Is_Issue()
    {
        var expr = new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(-8), new ConstExpr(0.5));
        var issues = ExprValidators.WellDef().Validate(expr);

        var i = Assert.Single(issues);
        Assert.Equal(WellDefExprIssueKind.PowerNegativeToNonInteger, i.Kind);
    }

    [Fact]
    public void Negative_Base_Integer_Exponent_Is_OK()
    {
        var expr = new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(-8), new ConstExpr(3));
        var issues = ExprValidators.WellDef().Validate(expr);
        Assert.Empty(issues);
    }

    [Fact]
    public void Positive_Base_Real_Exponent_Is_OK()
    {
        var expr = new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(2), new ConstExpr(0.5));
        var issues = ExprValidators.WellDef().Validate(expr);
        Assert.Empty(issues);
    }

    [Fact]
    public void Path_Is_Correct_For_Nested_Issue()
    {
        //   Add( 5 , Pow(0, -1) )
        var expr = new BinaryExpr(
            BinaryExprOp.Add,
            new ConstExpr(5),
            new BinaryExpr(BinaryExprOp.Pow, new ConstExpr(0), new ConstExpr(-1))
        );

        var issues = ExprValidators.WellDef().Validate(expr);
        var i = Assert.Single(issues);
        Assert.True(i.Path.SequenceEqual(new[] { 1 })); // right child of root
    }
}
