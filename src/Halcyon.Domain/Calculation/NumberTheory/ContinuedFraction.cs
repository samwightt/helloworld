using System.Numerics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Continued fraction expansions of rationals and square roots, and the convergents they produce.</summary>
internal static class ContinuedFraction
{
    /// <summary>Expands a rational into its (finite) continued fraction <c>[a0; a1, a2, …]</c>.</summary>
    /// <param name="value">Any rational.</param>
    /// <returns>The terms; the first may be zero or negative, the rest are positive.</returns>
    public static IReadOnlyList<BigInteger> Expand(Fraction value)
    {
        var terms = new List<BigInteger>();
        var (p, q) = (value.Numerator, value.Denominator);
        while (!q.IsZero)
        {
            var floor = BigInteger.Divide(p - (p.Sign < 0 && !(p % q).IsZero ? q - 1 : 0), q);
            terms.Add(floor);
            (p, q) = (q, p - (floor * q));
        }

        return terms;
    }

    /// <summary>Expands the square root of a non-square whole number into its leading term and repeating period.</summary>
    /// <param name="n">A positive whole number.</param>
    /// <returns>The integer part and the repeating terms; the period is empty when <paramref name="n" /> is a perfect square.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n" /> is below 1.</exception>
    public static (BigInteger Leading, IReadOnlyList<BigInteger> Period) SquareRoot(BigInteger n)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(n, BigInteger.One);
        var root = IntegerSquareRoot(n);
        if (root * root == n)
        {
            return (root, []);
        }

        var period = new List<BigInteger>();
        BigInteger m = 0, d = 1, a = root;
        do
        {
            m = (d * a) - m;
            d = (n - (m * m)) / d;
            a = (root + m) / d;
            period.Add(a);
        }
        while (a != 2 * root);

        return (root, period);
    }

    /// <summary>Lists the convergents (best rational approximations) of a sequence of terms.</summary>
    /// <param name="terms">Continued fraction terms.</param>
    /// <returns>One fraction per prefix of the terms.</returns>
    public static IReadOnlyList<Fraction> Convergents(IReadOnlyList<BigInteger> terms)
    {
        var result = new List<Fraction>(terms.Count);
        BigInteger previousTop = 0, top = 1, previousBottom = 1, bottom = 0;
        foreach (var term in terms)
        {
            (previousTop, top) = (top, (term * top) + previousTop);
            (previousBottom, bottom) = (bottom, (term * bottom) + previousBottom);
            result.Add(new Fraction(top, bottom));
        }

        return result;
    }

    private static BigInteger IntegerSquareRoot(BigInteger n)
    {
        var x = (BigInteger)Math.Sqrt((double)n);
        while (x * x > n)
        {
            x--;
        }

        while ((x + 1) * (x + 1) <= n)
        {
            x++;
        }

        return x;
    }
}
