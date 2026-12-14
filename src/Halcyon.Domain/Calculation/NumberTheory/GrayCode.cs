using System.Numerics;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>The reflected binary Gray code, in which consecutive numbers differ in exactly one bit.</summary>
internal static class GrayCode
{
    /// <summary>The widest table that can be listed.</summary>
    public const int MostTableBits = 12;

    /// <summary>Converts an ordinary number to its Gray code.</summary>
    /// <param name="number">A non-negative whole number.</param>
    /// <returns>The Gray code value.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number" /> is negative.</exception>
    public static BigInteger Encode(BigInteger number)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(number.Sign);
        return number ^ (number >> 1);
    }

    /// <summary>Converts a Gray code back to the ordinary number.</summary>
    /// <param name="gray">A non-negative whole number holding Gray code bits.</param>
    /// <returns>The ordinary number.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="gray" /> is negative.</exception>
    public static BigInteger Decode(BigInteger gray)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gray.Sign);
        var number = gray;
        for (var rest = gray >> 1; !rest.IsZero; rest >>= 1)
        {
            number ^= rest;
        }

        return number;
    }

    /// <summary>Writes a number in binary, padded with zeros to a width.</summary>
    /// <param name="number">A non-negative whole number.</param>
    /// <param name="width">The minimum number of digits.</param>
    /// <returns>The binary digits.</returns>
    public static string Binary(BigInteger number, int width)
    {
        var digits = new System.Text.StringBuilder();
        for (var rest = number; !rest.IsZero; rest >>= 1)
        {
            digits.Insert(0, rest.IsEven ? '0' : '1');
        }

        return digits.ToString().PadLeft(Math.Max(width, 1), '0');
    }

    /// <summary>Lists every Gray code of a given width, in order.</summary>
    /// <param name="bits">1 to <see cref="MostTableBits" />.</param>
    /// <returns>The Gray code of 0, 1, 2, … 2^bits − 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="bits" /> is out of range.</exception>
    public static IReadOnlyList<int> Table(int bits)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(bits, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bits, MostTableBits);
        return [.. Enumerable.Range(0, 1 << bits).Select(index => index ^ (index >> 1))];
    }
}
