using System.Numerics;
using System.Text;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Reading and writing whole numbers in any base from 2 to 36, and drawing a number's bits.</summary>
internal static class NumberBases
{
    /// <summary>The smallest and largest base accepted.</summary>
    public const int LeastBase = 2, MostBase = 36;

    private const string Digits = "0123456789abcdefghijklmnopqrstuvwxyz";

    /// <summary>Reads a number.</summary>
    /// <param name="text">The number: optional sign, then digits (any case), with underscores allowed as separators; when <paramref name="numberBase" /> is <see langword="null" />, a <c>0x</c>, <c>0b</c> or <c>0o</c> prefix chooses the base and no prefix means decimal.</param>
    /// <param name="numberBase">The base the digits are in, or <see langword="null" /> to detect it.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException">The text is empty or has a digit that does not belong to the base.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The base is out of range.</exception>
    public static BigInteger Parse(string text, int? numberBase)
    {
        var body = text.Trim().Replace("_", string.Empty);
        var negative = body.StartsWith('-');
        body = body.TrimStart('-', '+');
        var radix = numberBase ?? 10;
        if (numberBase is null && body.Length > 2 && body[0] == '0' && char.ToLowerInvariant(body[1]) is 'x' or 'b' or 'o')
        {
            radix = char.ToLowerInvariant(body[1]) switch { 'x' => 16, 'b' => 2, _ => 8 };
            body = body[2..];
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(radix, LeastBase);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(radix, MostBase);
        if (body.Length == 0)
        {
            throw new FormatException("There is no number to read.");
        }

        var value = BigInteger.Zero;
        foreach (var digit in body.ToLowerInvariant())
        {
            var place = Digits.IndexOf(digit);
            value = place < 0 || place >= radix
                ? throw new FormatException($"'{digit}' is not a digit in base {radix}.")
                : (value * radix) + place;
        }

        return negative ? -value : value;
    }

    /// <summary>Writes a number.</summary>
    /// <param name="value">The value.</param>
    /// <param name="numberBase">The base, <see cref="LeastBase" /> to <see cref="MostBase" />.</param>
    /// <returns>The digits, lower case, with a leading minus for a negative number.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The base is out of range.</exception>
    public static string Format(BigInteger value, int numberBase)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(numberBase, LeastBase);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(numberBase, MostBase);
        if (value.IsZero)
        {
            return "0";
        }

        var digits = new StringBuilder();
        for (var rest = BigInteger.Abs(value); rest > 0; rest /= numberBase)
        {
            digits.Insert(0, Digits[(int)(rest % numberBase)]);
        }

        return (value.Sign < 0 ? "-" : string.Empty) + digits;
    }

    /// <summary>Draws a non-negative number's bits.</summary>
    /// <param name="value">The value, zero or more.</param>
    /// <returns>Two lines: the bit positions (as the last digit of each position, the highest first) above the bits, in groups of four, padded to a whole number of bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value" /> is negative.</exception>
    public static string DrawBits(BigInteger value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        var bits = Format(value, 2).PadLeft(Math.Max(8, (int)Math.Ceiling(Format(value, 2).Length / 8.0) * 8), '0');
        var groups = Enumerable.Range(0, bits.Length / 4).Select(group => bits.Substring(group * 4, 4)).ToArray();
        var ruler = Enumerable.Range(0, bits.Length / 4).Select(group => new string(Enumerable.Range(0, 4).Select(bit => (char)('0' + ((bits.Length - 1 - ((group * 4) + bit)) % 10))).ToArray()));
        return string.Join(' ', ruler) + "\n" + string.Join(' ', groups);
    }
}
