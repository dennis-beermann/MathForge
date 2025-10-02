using System.Linq;
using MathForge;
using Xunit;

namespace MathForge.Tests.Validation;

public class PowerDomainTests
{
    [Fact]
    public void Zero_To_Zero_Is_Issue()
    {
        var expr = new BinaryExpr(BinaryOp.Pow, new ConstExpr(0), new ConstExpr(0));
        var issues = Validators.WellDefinedness().Validate(expr);

        var i = Assert.Single(issues);
        Assert.Equal(WellDefinednessIssueKind.PowerZeroToNonPositive, i.Kind);
    }

    [Fact]
    public void Zero_To_Negative_Is_Issue()
    {
        var expr = new BinaryExpr(BinaryOp.Pow, new ConstExpr(0), new ConstExpr(-1));
        var issues = Validators.WellDefinedness().Validate(expr);

        var i = Assert.Single(issues);
        Assert.Equal(WellDefinednessIssueKind.PowerZeroToNonPositive, i.Kind);
    }

    [Fact]
    public void Negative_Base_NonInteger_Exponent_Is_Issue()
    {
        var expr = new BinaryExpr(BinaryOp.Pow, new ConstExpr(-8), new ConstExpr(0.5));
        var issues = Validators.WellDefinedness().Validate(expr);

        var i = Assert.Single(issues);
        Assert.Equal(WellDefinednessIssueKind.PowerNegativeToNonInteger, i.Kind);
    }

    [Fact]
    public void Negative_Base_Integer_Exponent_Is_OK()
    {
        var expr = new BinaryExpr(BinaryOp.Pow, new ConstExpr(-8), new ConstExpr(3));
        var issues = Validators.WellDefinedness().Validate(expr);
        Assert.Empty(issues);
    }

    [Fact]
    public void Positive_Base_Real_Exponent_Is_OK()
    {
        var expr = new BinaryExpr(BinaryOp.Pow, new ConstExpr(2), new ConstExpr(0.5));
        var issues = Validators.WellDefinedness().Validate(expr);
        Assert.Empty(issues);
    }

    [Fact]
    public void Path_Is_Correct_For_Nested_Issue()
    {
        //   Add( 5 , Pow(0, -1) )
        var expr = new BinaryExpr(
            BinaryOp.Add,
            new ConstExpr(5),
            new BinaryExpr(BinaryOp.Pow, new ConstExpr(0), new ConstExpr(-1))
        );

        var issues = Validators.WellDefinedness().Validate(expr);
        var i = Assert.Single(issues);
        Assert.True(i.Path.SequenceEqual(new[] { 1 })); // right child of root
    }
}
