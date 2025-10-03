namespace MathForge;

/// <summary>
/// Base type for all conditional expressions.
/// </summary>
public abstract record class Pred
{ 
    /// <summary>
    /// Implicitly converts a boolean value into a constant predicate.
    /// </summary>
    /// <param name="v">The boolean value to wrap.</param>
    /// <returns>A predicate that always evaluates to the provided boolean value.</returns>
    public static implicit operator Pred(bool v) => new ConstPred(v);
}

