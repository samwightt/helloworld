using System.Globalization;
using System.Numerics;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Solves systems of congruences <c>x ≡ r (mod m)</c> by the Chinese remainder theorem, including moduli that share factors.</summary>
internal static class ChineseRemainder
{
    /// <summary>The most congruences accepted.</summary>
    public const int MostCongruences = 20;

    /// <summary>One congruence.</summary>
    /// <param name="Remainder">The remainder, 0 or more.</param>
    /// <param name="Modulus">The modulus, 1 or more.</param>
    public readonly record struct Congruence(BigInteger Remainder, BigInteger Modulus);

    /// <summary>Parses a congruence written <c>remainder:modulus</c>.</summary>
    /// <param name="text">The text, such as <c>2:3</c>.</param>
    /// <returns>The congruence, with the remainder reduced below the modulus.</returns>
    /// <exception cref="FormatException">The text is not a whole remainder and a positive modulus.</exception>
    public static Congruence Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var parts = text.Split(':');
        if (parts.Length != 2
            || !BigInteger.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var remainder)
            || !BigInteger.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var modulus) || modulus < 1)
        {
            throw new FormatException($"'{text}' is not a congruence; write it as remainder:modulus with a modulus of at least 1.");
        }

        return new Congruence(remainder % modulus, modulus);
    }

    /// <summary>Finds the numbers satisfying every congruence at once.</summary>
    /// <param name="congruences">1 to <see cref="MostCongruences" /> congruences.</param>
    /// <returns>The smallest non-negative solution and the modulus it repeats with (the least common multiple of the moduli), or <see langword="null" /> when the congruences contradict each other.</returns>
    /// <exception cref="ArgumentException">There are no congruences or too many.</exception>
    public static Congruence? Solve(IReadOnlyList<Congruence> congruences)
    {
        ArgumentNullException.ThrowIfNull(congruences);
        if (congruences.Count is 0 or > MostCongruences)
        {
            throw new ArgumentException($"Give 1 to {MostCongruences} congruences.", nameof(congruences));
        }

        var solution = congruences[0];
        foreach (var next in congruences.Skip(1))
        {
            if (Merge(solution, next) is not { } merged)
            {
                return null;
            }

            solution = merged;
        }

        return solution;
    }

    private static Congruence? Merge(Congruence first, Congruence second)
    {
        var (gcd, coefficient, _) = Euclid.Bezout(first.Modulus, second.Modulus);
        var difference = second.Remainder - first.Remainder;
        if (!(difference % gcd).IsZero)
        {
            return null;
        }

        var lcm = first.Modulus / gcd * second.Modulus;
        var step = difference / gcd * coefficient % (second.Modulus / gcd);
        var value = (first.Remainder + (first.Modulus * step)) % lcm;
        return new Congruence(value.Sign < 0 ? value + lcm : value, lcm);
    }
}
