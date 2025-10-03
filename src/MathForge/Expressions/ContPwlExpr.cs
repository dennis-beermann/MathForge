using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace MathForge;

/// <summary>
/// Represents a continuous piecewise linear expression.
/// </summary>
public sealed record class ContPwlExpr : Expr
{
    /// <summary>
    /// Defines how values are extrapolated outside the range covered by <see cref="Nodes"/>.
    /// </summary>
    public enum ExtrapolationMode
    {
        /// <summary>Extrapolates by holding the nearest endpoint value constant outside the node range.</summary>
        Constant,
        /// <summary>Extrapolates by extending the first and last linear segments beyond the node range.</summary>
        Linear
    }

    /// <summary>The argument expression over which the piecewise linear function is defined.</summary>
    public required Expr Arg { get; init; }

    /// <summary>The sorted, strictly increasing list of two or more nodes connecting the segments of the piecewise linear function.</summary>
    public required IReadOnlyList<double> Nodes { get; init; }

    /// <summary>The function values corresponding to each node in <see cref="Nodes"/>.</summary>
    public required IReadOnlyList<double> Values { get; init; }

    /// <summary>Specifies how the function is extrapolated for argument values outside the range defined by <see cref="Nodes"/>.</summary>
    public ExtrapolationMode Extrapolation { get; init; } = ExtrapolationMode.Constant;

    /// <summary>Numerical tolerance used for internal floating-point comparisons (default 1e-12) for monotonicity and convexity checks.</summary>
    public double Eps { get; init; } = 1e-12;

    /// <summary>The per-segment slopes of the piecewise linear function; each slope corresponds to the interval between successive <see cref="Nodes"/>.</summary>
    public IReadOnlyList<double> Slopes => _slopes;

    /// <summary>The smallest node value (first element of <see cref="Nodes"/>).</summary>
    public double XMin => Nodes[0];

    /// <summary>The largest node value (last element of <see cref="Nodes"/>).</summary>
    public double XMax => Nodes[^1];

    private ReadOnlyCollection<double> _slopes = default!;

    private ContPwlExpr() { }

    /// <summary>
    /// Creates a continuous piecewise linear expression from the given argument, nodes and values.
    /// </summary>
    /// <param name="arg">The argument expression.</param>
    /// <param name="nodes">Strictly increasing list (length >= 2) of node x-coordinates.</param>
    /// <param name="values">Function values corresponding one-to-one with <paramref name="nodes"/>.</param>
    /// <param name="extrapolation">Strategy for extrapolating outside the node range.</param>
    /// <param name="eps">Positive tolerance used when validating monotonicity or convexity.</param>
    /// <returns>A new immutable <see cref="ContPwlExpr"/> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any required argument is null.</exception>
    /// <exception cref="ArgumentException">Thrown when node/value counts mismatch or nodes are not strictly increasing.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="eps"/> is non‑positive.</exception>
    public static ContPwlExpr Create(
        Expr arg,
        IReadOnlyList<double> nodes,
        IReadOnlyList<double> values,
        ExtrapolationMode extrapolation = ExtrapolationMode.Constant,
        double eps = 1e-12
    )
    {
        if (arg is null) throw new ArgumentNullException(nameof(arg));
        if (nodes is null) throw new ArgumentNullException(nameof(nodes));
        if (values is null) throw new ArgumentNullException(nameof(values));

        if (nodes.Count < 2)
            throw new ArgumentException("At least two nodes are required to define a piecewise linear function.", nameof(nodes));
        if (nodes.Count != values.Count)
            throw new ArgumentException("The number of nodes must match the number of values.", nameof(values));

        if (eps <= 0)
            throw new ArgumentOutOfRangeException(nameof(eps), "eps must be positive.");

        // Validate ordering and finiteness
        for (int i = 0; i < nodes.Count; i++)
        {
            if (!double.IsFinite(nodes[i]) || !double.IsFinite(values[i]))
                throw new ArgumentException("Nodes and values must be finite numbers.", nameof(nodes));
            if (i > 0 && !(nodes[i] > nodes[i - 1] + eps))
                throw new ArgumentException("Nodes must be in strictly increasing order.", nameof(nodes));
        }

        // Calculate slopes
        var slopes = new double[nodes.Count - 1];
        for (int i = 0; i < slopes.Length; i++)
        {
            slopes[i] = (values[i + 1] - values[i]) / (nodes[i + 1] - nodes[i]);
        }

        // Copy to read-only, keep node immutable
        var nodesRo = new ReadOnlyCollection<double>(nodes.ToArray());
        var valuesRo = new ReadOnlyCollection<double>(values.ToArray());
        var slopesRo = Array.AsReadOnly(slopes);

        // Create and return instance
        var inst = new ContPwlExpr
        {
            Arg = arg,
            Nodes = nodesRo,
            Values = valuesRo,
            Extrapolation = extrapolation,
            Eps = eps
        };
        inst._slopes = slopesRo;
        return inst;
    }

    /// <summary>
    /// Locates the segment index containing x relative to the node breakpoints.
    /// </summary>
    /// <param name="x">The point at which to locate the segment.</param>
    /// <returns>
    /// -1 if x &lt; XMin; Nodes.Count - 1 if x &gt; XMax; otherwise the index i such that Nodes[i] &lt;= x &lt; Nodes[i+1].
    /// </returns>
    public int LocateSegment(double x)
    {
        // Outside of bounds
        if (x < XMin) return -1;
        if (x > XMax) return Nodes.Count - 1;

        // Binary search
        int low = 0, high = Nodes.Count - 1;
        while (high - low > 1)
        {
            int mid = (low + high) >> 1;
            if (x < Nodes[mid]) high = mid; else low = mid;
        }
        return low;
    }

    /// <summary>
    /// Evaluates the piecewise linear function at the point <paramref name="x"/>, applying the configured extrapolation strategy outside the domain [XMin, XMax].
    /// </summary>
    /// <param name="x">The point at which to evaluate the function.</param>
    /// <returns>The interpolated (or extrapolated) function value.</returns>
    public double Evaluate(double x)
    {
        if (x <= XMin)
        {
            if (Extrapolation == ExtrapolationMode.Constant) return Values[0];
            return Values[0] + Slopes[0] * (x - XMin);
        }
        if (x >= XMax)
        {
            if (Extrapolation == ExtrapolationMode.Constant) return Values[^1];
            return Values[^1] + Slopes[^1] * (x - XMax);
        }

        int i = LocateSegment(x);
        return Values[i] + Slopes[i] * (x - Nodes[i]);
    }

    /// <summary>
    /// Returns a concise string representation of the piecewise linear expression including its argument and (node,value) pairs.
    /// </summary>
    public override string ToString()
    {
        var pairs = string.Join(", ", Nodes.Zip(Values, (x, y) => $"({x:G4},{y:G4})"));
        return $"cont_pwl({Arg}, [{pairs}])";
    }
}