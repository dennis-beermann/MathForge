namespace MathForge;

/// <summary>
/// Represents a binary predicate composed of a left and right predicate combined with a binary predicate operator.
/// </summary>
public sealed record class BinaryPred : Pred
{
    /// <summary>
    /// The operator that defines how the left and right predicates are combined.
    /// </summary>
    public BinaryPredOp Op { get; init; }

    /// <summary>
    /// The left side predicate.
    /// </summary>
    public Pred Left { get; init; }

    /// <summary>
    /// The right side predicate.
    /// </summary>
    public Pred Right { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryPred"/> record with the specified operator and operand predicates.
    /// </summary>
    /// <param name="op">The binary predicate operator.</param>
    /// <param name="left">The left operand predicate.</param>
    /// <param name="right">The right operand predicate.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="left"/> or <paramref name="right"/> is null.</exception>
    public BinaryPred(BinaryPredOp op, Pred left, Pred right)
    {
        Op = op;
        Left = left ?? throw new ArgumentNullException(nameof(left));
        Right = right ?? throw new ArgumentNullException(nameof(right));
    }
}