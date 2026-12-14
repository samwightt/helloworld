using System.Numerics;
using System.Text;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Computes the decimal digits of famous constants with exact big-integer arithmetic, and searches them for a pattern.</summary>
internal static class ConstantDigits
{
    /// <summary>The most decimals computed; the series stay well under a second at this size.</summary>
    public const int MostDecimals = 5000;

    /// <summary>The names the constants go by.</summary>
    public static IReadOnlyList<string> Names { get; } = ["pi", "e", "sqrt2", "phi"];

    /// <summary>Computes a constant to a number of decimals, truncated rather than rounded.</summary>
    /// <param name="name">One of <see cref="Names" />.</param>
    /// <param name="decimals">1 to <see cref="MostDecimals" />.</param>
    /// <returns>The digits after the decimal point; the integer part is always a single digit, returned by <see cref="IntegerPart" />.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="decimals" /> is out of range.</exception>
    /// <exception cref="ArgumentException"><paramref name="name" /> is not one of <see cref="Names" />.</exception>
    public static string Decimals(string name, int decimals)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(decimals, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(decimals, MostDecimals);
        const int guard = 12;
        var one = BigInteger.Pow(10, decimals + guard);
        var scaled = name switch
        {
            "pi" => (16 * ArcTangentOfInverse(5, one)) - (4 * ArcTangentOfInverse(239, one)),
            "e" => Euler(one),
            "sqrt2" => SquareRoot(2 * one * one),
            "phi" => (one + SquareRoot(5 * one * one)) / 2,
            _ => throw new ArgumentException($"Unknown constant '{name}'.", nameof(name)),
        };

        var text = scaled.ToString().PadLeft(decimals + guard + 1, '0');
        return text.Substring(1, decimals);
    }

    /// <summary>Gets the digit before the decimal point (3 for pi, 2 for e, 1 for the square root of two, 1 for phi).</summary>
    /// <param name="name">One of <see cref="Names" />.</param>
    /// <returns>The integer part.</returns>
    /// <exception cref="ArgumentException"><paramref name="name" /> is not one of <see cref="Names" />.</exception>
    public static char IntegerPart(string name) => name switch
    {
        "pi" => '3',
        "e" => '2',
        "sqrt2" or "phi" => '1',
        _ => throw new ArgumentException($"Unknown constant '{name}'.", nameof(name)),
    };

    /// <summary>Finds where a digit string first appears in a run of decimals.</summary>
    /// <param name="decimals">The digits after the decimal point.</param>
    /// <param name="pattern">The digits to look for.</param>
    /// <returns>The 1-based position of the first match (the first decimal is position 1), or <see langword="null" /> when it does not occur.</returns>
    public static int? Find(string decimals, string pattern)
    {
        ArgumentException.ThrowIfNullOrEmpty(pattern);
        var index = decimals.IndexOf(pattern, StringComparison.Ordinal);
        return index < 0 ? null : index + 1;
    }

    /// <summary>Spaces a digit string into groups.</summary>
    /// <param name="digits">The digits.</param>
    /// <param name="size">The group size; 0 means no grouping.</param>
    /// <returns>The digits with a space after every <paramref name="size" /> of them.</returns>
    public static string Group(string digits, int size)
    {
        if (size <= 0)
        {
            return digits;
        }

        var builder = new StringBuilder();
        for (var index = 0; index < digits.Length; index += size)
        {
            builder.Append(builder.Length > 0 ? " " : string.Empty).Append(digits, index, Math.Min(size, digits.Length - index));
        }

        return builder.ToString();
    }

    private static BigInteger ArcTangentOfInverse(int x, BigInteger one)
    {
        var square = x * x;
        var term = one / x;
        var sum = term;
        for (var k = 1; !term.IsZero; k++)
        {
            term /= square;
            sum += (k % 2 == 0 ? 1 : -1) * (term / ((2 * k) + 1));
        }

        return sum;
    }

    private static BigInteger Euler(BigInteger one)
    {
        BigInteger term = one;
        var sum = BigInteger.Zero;
        for (var k = 1; !term.IsZero; k++)
        {
            sum += term;
            term /= k;
        }

        return sum;
    }

    private static BigInteger SquareRoot(BigInteger value)
    {
        var guess = BigInteger.One << (int)((value.GetBitLength() / 2) + 1);
        while (true)
        {
            var next = (guess + (value / guess)) >> 1;
            if (next >= guess)
            {
                return guess;
            }

            guess = next;
        }
    }
}
