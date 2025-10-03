using System;
using System.Linq;
using MathForge;
using Xunit;

namespace MathForge.Tests.Extraction;

public class SymbLinearExtractorTests
{
    [Fact]
    public void PureConstant_Extracts_As_Constant()
    {
        Expr e = new ConstExpr(5);
        var ok = SymbLinearFormExtractor.TryExtract(e, out var form);

        Assert.True(ok);
        Assert.Equal(5.0, form.Const);
        Assert.Empty(form.Coeffs);
        Assert.True(form.IsZero == false);
    }

    [Fact]
    public void Zero_Extracts_As_ZeroForm()
    {
        Expr e = new ConstExpr(0);
        Assert.True(SymbLinearFormExtractor.TryExtract(e, out var form));
        Assert.Equal(0.0, form.Const);
        Assert.Empty(form.Coeffs);
        Assert.True(form.IsZero);
    }

    [Fact]
    public void Simple_Affine_Succeeds()
    {
        var X = new SymbExpr("X");
        var Y = new SymbExpr("Y");

        // 5*X - 3*Y - 3
        Expr e = new BinaryExpr(
            BinaryExprOp.Sub,
            new BinaryExpr(
                BinaryExprOp.Sub,
                new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(5), X),
                new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(3), Y)),
            new ConstExpr(3));

        var ok = SymbLinearFormExtractor.TryExtract(e, out var form);
        Assert.True(ok);

        Assert.Equal(-3.0, form.Const);
        Assert.Equal(5.0, form.Get(new SymbExpr("X"))); // key equality by value (record)
        Assert.Equal(-3.0, form.Get(new SymbExpr("Y")));
        Assert.DoesNotContain(form.Symbols, s => s is { Name: "Z" });
    }

    [Fact]
    public void Unary_Negation_Scales_Correctly()
    {
        var X = new SymbExpr("X");
        // -(2*X - 4) => -2*X + 4
        Expr e = new UnaryExpr(
            UnaryExprOp.Neg,
            new BinaryExpr(
                BinaryExprOp.Sub,
                new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2), X),
                new ConstExpr(4)));

        var ok = SymbLinearFormExtractor.TryExtract(e, out var form);
        Assert.True(ok);

        Assert.Equal(4.0, form.Const);
        Assert.Equal(-2.0, form.Get(new SymbExpr("X")));
    }

    [Fact]
    public void Multiply_By_Constant_On_Either_Side_Works()
    {
        var X = new SymbExpr("X");

        Expr leftConst  = new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(3), X); // 3*X
        Expr rightConst = new BinaryExpr(BinaryExprOp.Mul, X, new ConstExpr(3)); // X*3

        Assert.True(SymbLinearFormExtractor.TryExtract(leftConst, out var f1));
        Assert.Equal(3.0, f1.Get(new SymbExpr("X")));
        Assert.Equal(0.0, f1.Const);

        Assert.True(SymbLinearFormExtractor.TryExtract(rightConst, out var f2));
        Assert.Equal(3.0, f2.Get(new SymbExpr("X")));
        Assert.Equal(0.0, f2.Const);
    }

    [Fact]
    public void Divide_By_NonZero_Constant_Works()
    {
        var X = new SymbExpr("X");
        // (X + 2) / 2 => 0.5*X + 1
        Expr numerator = new BinaryExpr(BinaryExprOp.Add, X, new ConstExpr(2));
        Expr expr = new BinaryExpr(BinaryExprOp.Div, numerator, new ConstExpr(2));

        var ok = SymbLinearFormExtractor.TryExtract(expr, out var form);
        Assert.True(ok);

        Assert.Equal(1.0, form.Const);
        Assert.Equal(0.5, form.Get(new SymbExpr("X")));
    }

    [Fact]
    public void Divide_By_Zero_Fails()
    {
        var X = new SymbExpr("X");
        Expr expr = new BinaryExpr(BinaryExprOp.Div, X, new ConstExpr(0));

        var ok = SymbLinearFormExtractor.TryExtract(expr, out var _);
        Assert.False(ok);
    }

    [Fact]
    public void Divide_By_NonConstant_Fails()
    {
        var X = new SymbExpr("X");
        var Y = new SymbExpr("Y");
        Expr expr = new BinaryExpr(BinaryExprOp.Div, X, Y);

        var ok = SymbLinearFormExtractor.TryExtract(expr, out var _);
        Assert.False(ok);
    }

    [Fact]
    public void Nonlinear_Product_Fails()
    {
        var X = new SymbExpr("X");
        var Y = new SymbExpr("Y");
        Expr expr = new BinaryExpr(BinaryExprOp.Mul, X, Y);

        var ok = SymbLinearFormExtractor.TryExtract(expr, out var _);
        Assert.False(ok);
    }

    [Fact]
    public void Add_LeftAffine_RightNonAffine_Fails_Transactionally()
    {
        var X = new SymbExpr("X");
        var Y = new SymbExpr("Y");

        // left = 2*X (affine), right = X*Y (non-affine)
        Expr expr = new BinaryExpr(
            BinaryExprOp.Add,
            new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2), X),
            new BinaryExpr(BinaryExprOp.Mul, X, Y));

        var ok = SymbLinearFormExtractor.TryExtract(expr, out var _);
        Assert.False(ok);
    }

    [Fact]
    public void Symbols_Lists_All_Symbolic_Terms()
    {
        var X = new SymbExpr("X");
        var Y = new SymbExpr("Y");
        Expr expr = new BinaryExpr(
            BinaryExprOp.Sub,
            new BinaryExpr(BinaryExprOp.Add,
                new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2), X),
                new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(3), Y)),
            new ConstExpr(1));

        Assert.True(SymbLinearFormExtractor.TryExtract(expr, out var form));

        var names = form.Symbols.Select(s => s.Name).OrderBy(n => n).ToArray();
        Assert.Equal(new[] { "X", "Y" }, names);
        Assert.Equal(-1.0, form.Const);
    }

    [Fact]
    public void Same_Name_Different_Instances_Are_Equal_As_Keys()
    {
        // This relies on SymbExpr being a record with value equality by Name.
        var X1 = new SymbExpr("X");
        var X2 = new SymbExpr("X");

        Expr expr = new BinaryExpr(
            BinaryExprOp.Add,
            new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(2), X1),
            new BinaryExpr(BinaryExprOp.Mul, new ConstExpr(3), X1));

        Assert.True(SymbLinearFormExtractor.TryExtract(expr, out var form));

        // Query with a different instance but same name should hit the same key
        Assert.Equal(5.0, form.Get(X2));
    }
}
