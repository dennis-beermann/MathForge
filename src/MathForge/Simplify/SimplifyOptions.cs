namespace MathForge;

/// <summary>Options for simplifying expressions.</summary>
public sealed class SimplifyOptions
{
    /// <summary>Fold unary/binary operations when all inputs are constant.</summary>
    public bool FoldConstants { get; init; } = true;
    /// <summary>Remove unary plus operators (e.g., +(x) => x).</summary>
    public bool PositiveUnary { get; init; } = true;
    /// <summary>Remove double negatives (e.g., -(-x) becomes x).</summary>
    public bool DoubleNegatives { get; init; } = true;
    /// <summary>Remove neutral elements (e.g., x + 0 => x).</summary>
    public bool NeutralElements { get; init; } = true;
    /// <summary>Remove double logical negations (e.g., !!x => x).</summary>
    public bool DoubleNots { get; init; } = true;


    /// <summary>Gets the default set of simplify options.</summary>
    public static SimplifyOptions Default { get; } = new();
}