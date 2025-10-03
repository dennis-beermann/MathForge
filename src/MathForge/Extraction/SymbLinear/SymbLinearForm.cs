namespace MathForge;

/// <summary>
/// Represents a linear form defined as Const + sum(coeff * symbol) for the given coefficients.
/// </summary>
/// <param name="Const">The constant term of the linear form.</param>
/// <param name="Coeffs">Dictionary mapping each symbolic expression to its coefficient.</param>
public sealed record SymbLinearForm
(
    double Const,
    IReadOnlyDictionary<SymbExpr, double> Coeffs
)
{
    /// <summary>
    /// Gets the coefficient associated with the specified symbolic expression (0.0 if absent).
    /// </summary>
    /// <param name="s">The symbolic expression whose coefficient to retrieve.</param>
    /// <returns>The coefficient value or 0.0 if not present.</returns>
    public double Get(SymbExpr s) => Coeffs.TryGetValue(s, out var a) ? a : 0.0;

    /// <summary>
    /// Gets the collection of symbolic expressions that appear (have an associated coefficient) in this linear form.
    /// </summary>
    public IReadOnlyCollection<SymbExpr> Symbols => (IReadOnlyCollection<SymbExpr>)Coeffs.Keys;

    /// <summary>
    /// Gets a value indicating whether this linear form is identically zero (constant term is 0 and there are no symbolic coefficients).
    /// </summary>
    public bool IsZero => Const == 0 && Coeffs.Count == 0;
}
