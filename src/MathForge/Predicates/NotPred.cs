namespace MathForge;

/// <summary>
/// Represents the logical negation of a predicate.
/// </summary>
/// <seealso cref="Pred"/>
public sealed record class NotPred : Pred
{
    /// <summary>
    /// The predicate whose logical negation this instance represents.
    /// </summary>
    public Pred Arg { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="NotPred"/> class.
    /// </summary>
    /// <param name="arg">The predicate to negate.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="arg"/> is null.</exception>
    public NotPred(Pred arg)
    {
        Arg = arg ?? throw new ArgumentNullException(nameof(arg));
    }
}