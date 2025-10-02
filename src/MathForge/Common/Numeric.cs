using System;
using System.Runtime.CompilerServices;

namespace MathForge;

internal static class Numeric
{
    /// <summary>Checks for finite (not NaN or Infinity) value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsFinite(double v) => !(double.IsNaN(v) || double.IsInfinity(v));

    /// <summary>Exact IEEE-754 integer check (no tolerance).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsExactInteger(double v) => IsFinite(v) && v == Math.Truncate(v);

    /// <summary>Normalize -0.0 to +0.0 (nice for printing and equality).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double NormalizeSignedZero(double v) => v == 0.0 ? 0.0 : v;

    /// <summary>Try 1/x; returns false if the reciprocal is non-finite.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryFiniteReciprocal(double x, out double inv)
    {
        inv = 1.0 / x;
        if (!IsFinite(inv)) { inv = 0.0; return false; }
        inv = NormalizeSignedZero(inv);
        return true;
    }
}