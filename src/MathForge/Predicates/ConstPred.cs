namespace MathForge;

/// <summary>
/// Represents a constant boolean predicate that always evaluates to the specified value.
/// </summary>
public sealed record class ConstPred : Pred
{
    /// <summary>
    /// Gets the constant boolean value represented by this predicate.
    /// </summary>
    public bool Value { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConstPred"/> class with the specified constant boolean value.
    /// </summary>
    /// <param name="value">The constant boolean value represented by this predicate.</param>
        public ConstPred(bool value)
        {
            Value = value;
        }

    /// <summary>
    /// Returns the string representation of the constant predicate's boolean value.
    /// </summary>
    /// <returns>A string representation of the Value property.</returns>
    public override string ToString()=> Value.ToString();
}