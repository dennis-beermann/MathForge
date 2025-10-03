namespace MathForge;

/// <summary>
/// Provides factory methods for creating expression validators used to ensure mathematical expressions are well-defined.
/// </summary>
public static class ExprValidators
{
    /// <summary>
    /// Creates an expression validator that checks expressions for mathematical well-definedness.
    /// </summary>
    /// <returns>An <see cref="IExprValidator"/> that validates expression well-definedness.</returns>
    public static IExprValidator WellDef() => new WellDefValidator();
}