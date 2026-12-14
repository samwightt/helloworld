namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Prime factorisation of whole numbers, and what follows from it: divisors, and the Euler totient.</summary>
internal static class Factorization
{
    /// <summary>The smallest number factorised.</summary>
    public const long Least = 2;

    /// <summary>The largest number factorised; trial division to its square root stays instant.</summary>
    public const long Most = 1_000_000_000_000;

    /// <summary>Splits a number into prime powers by trial division.</summary>
    /// <param name="number"><see cref="Least" /> to <see cref="Most" />.</param>
    /// <returns>The primes in increasing order, each with its exponent (360 gives 2^3, 3^2, 5^1).</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number" /> is out of range.</exception>
    public static IReadOnlyList<(long Prime, int Exponent)> Factor(long number)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(number, Least);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(number, Most);
        var factors = new List<(long, int)>();
        var remaining = number;
        for (var candidate = 2L; candidate * candidate <= remaining; candidate += candidate == 2 ? 1 : 2)
        {
            var exponent = 0;
            for (; remaining % candidate == 0; remaining /= candidate)
            {
                exponent++;
            }

            if (exponent > 0)
            {
                factors.Add((candidate, exponent));
            }
        }

        if (remaining > 1)
        {
            factors.Add((remaining, 1));
        }

        return factors;
    }

    /// <summary>Lists every divisor of a number.</summary>
    /// <param name="factors">The number's factorisation from <see cref="Factor" />.</param>
    /// <returns>All divisors, 1 and the number included, in increasing order.</returns>
    public static IReadOnlyList<long> Divisors(IReadOnlyList<(long Prime, int Exponent)> factors)
    {
        var divisors = new List<long> { 1 };
        foreach (var (prime, exponent) in factors)
        {
            var known = divisors.Count;
            var power = 1L;
            for (var step = 0; step < exponent; step++)
            {
                power *= prime;
                divisors.AddRange(divisors.Take(known).Select(divisor => divisor * power));
            }
        }

        divisors.Sort();
        return divisors;
    }

    /// <summary>Counts the numbers up to a given one that share no factor with it (Euler's totient).</summary>
    /// <param name="factors">The number's factorisation from <see cref="Factor" />.</param>
    /// <returns>The totient.</returns>
    public static long Totient(IReadOnlyList<(long Prime, int Exponent)> factors)
    {
        var total = 1L;
        foreach (var (prime, exponent) in factors)
        {
            var power = 1L;
            for (var step = 1; step < exponent; step++)
            {
                power *= prime;
            }

            total *= power * (prime - 1);
        }

        return total;
    }

    /// <summary>Writes a factorisation as a product.</summary>
    /// <param name="factors">The factorisation from <see cref="Factor" />.</param>
    /// <param name="ascii">Whether to separate with <c>*</c> and write powers as <c>^</c> (always true for powers); otherwise the multiplication sign is used.</param>
    /// <returns>For example <c>2^3 × 3^2 × 5</c>.</returns>
    public static string Format(IReadOnlyList<(long Prime, int Exponent)> factors, bool ascii) =>
        string.Join(ascii ? " * " : " × ", factors.Select(factor => factor.Exponent == 1 ? $"{factor.Prime}" : $"{factor.Prime}^{factor.Exponent}"));
}
