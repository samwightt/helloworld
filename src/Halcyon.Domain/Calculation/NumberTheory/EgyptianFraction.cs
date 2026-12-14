using System.Numerics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Splits a positive rational into distinct unit fractions with the greedy (Fibonacci–Sylvester) method.</summary>
internal static class EgyptianFraction
{
    /// <summary>The most unit fractions produced before giving up.</summary>
    public const int MostTerms = 60;

    /// <summary>Decomposes a positive rational.</summary>
    /// <param name="value">A positive rational.</param>
    /// <returns>The whole part, the denominators of the unit fractions (distinct, increasing), and whether the list was cut short at <see cref="MostTerms" />.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value" /> is not positive.</exception>
    public static (BigInteger Whole, IReadOnlyList<BigInteger> Denominators, bool Truncated) Decompose(Fraction value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value.Numerator.Sign, 0);
        var whole = BigInteger.Divide(value.Numerator, value.Denominator);
        var rest = value - new Fraction(whole, 1);
        var denominators = new List<BigInteger>();
        while (!rest.IsZero && denominators.Count < MostTerms)
        {
            var next = (rest.Denominator + rest.Numerator - 1) / rest.Numerator;
            denominators.Add(next);
            rest -= new Fraction(1, next);
        }

        return (whole, denominators, !rest.IsZero);
    }
}
