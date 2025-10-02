namespace MathForge;

/// <summary>
/// Represents a symbolic expression with a name (e.g., a variable or a placeholder).
/// </summary>
public sealed record class SymbExpr : Expr
{
    /// <summary>The name of the symbolic expression.</summary>
    public string Name { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SymbExpr"/> class with the specified symbol name.
    /// </summary>
    /// <param name="name">The non-empty symbol name.</param>
    /// <exception cref="ArgumentException">Thrown when the provided name is null, empty, or whitespace.</exception>
    public SymbExpr(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Symbol name cannot be null/empty.", nameof(name));
        Name = name;
    }

    /// <inheritdoc />
    public override string ToString() => Name;
}