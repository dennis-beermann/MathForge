using System;
using System.Linq;
using Xunit;
using MathForge;

namespace MathForge.Tests.Validation.Predicates;

public sealed class WellDefPredicateValidationTests
{
    private static ConstExpr K(double v) => new(v);

    private static Expr Div(Expr l, Expr r) => new BinaryExpr(BinaryExprOp.Div, l, r);

    private static CmpPred CmpLte(Expr l, Expr r) => new(l, CmpOp.Le, r);

    [Fact]
    public void Validate_CmpPred_LeftExprIssue_IsReported_WithPathPrefix0()
    {
        // Left has division by zero -> Expr validator should flag it,
        // Pred validator must map it into a WellDefPredIssue at path prefix [0, ...].
        var leftBad  = Div(K(1), K(0));
        var rightOk  = K(5);
        var pred     = CmpLte(leftBad, rightOk);

        var validator = new WellDefValidator();
        var issues = validator.Validate(pred); // uses IPredValidator.Validate(Pred) :contentReference[oaicite:6]{index=6}

        Assert.NotEmpty(issues);
        var first = issues.First();
        Assert.Equal(WellDefPredIssueKind.ExprSubtreeInvalid, first.Kind); // mapped kind :contentReference[oaicite:7]{index=7}
        Assert.True(first.Path.Count >= 1 && first.Path[0] == 0, "Path should start with 0 for Left.");
    }

    [Fact]
    public void Validate_CmpPred_RightExprIssue_IsReported_WithPathPrefix1()
    {
        var leftOk   = K(2);
        var rightBad = Div(K(1), K(0));
        var pred     = CmpLte(leftOk, rightBad);

        var validator = new WellDefValidator();
        var issues = validator.Validate(pred);

        Assert.NotEmpty(issues);
        var first = issues.First();
        Assert.Equal(WellDefPredIssueKind.ExprSubtreeInvalid, first.Kind);
        Assert.True(first.Path.Count >= 1 && first.Path[0] == 1, "Path should start with 1 for Right.");
    }

    [Fact]
    public void Validate_WellDefined_CmpPred_HasNoIssues()
    {
        var pred = CmpLte(K(1), K(2)); // well-defined constants

        var validator = new WellDefValidator();
        var issues = validator.Validate(pred);

        Assert.Empty(issues);
    }

    [Fact]
    public void ValidateOrThrow_Throws_WellDefPredException_OnIssues()
    {
        var pred = CmpLte(Div(K(1), K(0)), K(3)); // Left is invalid

        var validator = new WellDefValidator();

        var ex = Assert.Throws<WellDefPredException>(() => validator.ValidateOrThrow(pred)); // throws on predicate issues :contentReference[oaicite:8]{index=8}
        Assert.Same(pred, ex.Root);
        Assert.NotEmpty(ex.Issues);
    }

    [Fact]
    public void Nested_Not_CmpPred_LeftIssue_PathStartsWith0_Then0()
    {
        // Not( Cmp( Div(1,0), <=, 3 ) )
        var inner = CmpLte(Div(K(1), K(0)), K(3));
        var pred  = new NotPred(inner); // nested predicate node :contentReference[oaicite:9]{index=9}

        var validator = new WellDefValidator();
        var issues = validator.Validate(pred);

        // Expect a path prefix [0, 0, ...]
        var first = Assert.Single(issues);
        Assert.Equal(WellDefPredIssueKind.ExprSubtreeInvalid, first.Kind);
        Assert.True(first.Path.Count >= 2 && first.Path[0] == 0 && first.Path[1] == 0,
            "Path should start with [0 (Not.Arg), 0 (Cmp.Left)].");
    }
}
