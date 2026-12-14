namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>How an aliquot sequence ended.</summary>
internal enum AliquotEnding
{
    /// <summary>The sequence reached 0 (it passed through a prime and then 1).</summary>
    Terminates,

    /// <summary>The start is perfect: it maps to itself.</summary>
    Perfect,

    /// <summary>The start belongs to a cycle of two numbers.</summary>
    Amicable,

    /// <summary>The start belongs to a cycle of three or more numbers.</summary>
    Sociable,

    /// <summary>The sequence fell into a cycle that does not include the start.</summary>
    JoinsCycle,

    /// <summary>A term passed <see cref="AliquotSequence.Limit" />, beyond what can be factored here.</summary>
    Escapes,

    /// <summary>The step limit was reached with no ending found (the sequence may still be growing).</summary>
    Unfinished,
}

/// <summary>An aliquot sequence: repeatedly replace a number by the sum of its proper divisors.</summary>
internal static class AliquotSequence
{
    /// <summary>The largest term that is followed any further.</summary>
    public const long Limit = Factorization.Most;

    /// <summary>The sum of a number's proper divisors (every divisor except the number itself).</summary>
    /// <param name="number">1 to <see cref="Limit" />.</param>
    /// <returns>The sum; 0 for 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number" /> is out of range.</exception>
    public static long ProperDivisorSum(long number)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(number, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(number, Limit);
        if (number == 1)
        {
            return 0;
        }

        var total = 1L;
        foreach (var (prime, exponent) in Factorization.Factor(number))
        {
            long power = 1, sum = 1;
            for (var step = 0; step < exponent; step++)
            {
                power *= prime;
                sum += power;
            }

            total *= sum;
        }

        return total - number;
    }

    /// <summary>Follows the sequence from a start until it ends, cycles, escapes or runs out of steps.</summary>
    /// <param name="start">1 to <see cref="Limit" />.</param>
    /// <param name="maxSteps">The most terms to compute after the start; at least 1.</param>
    /// <returns>The terms (without repeating the one a cycle returns to), how it ended, and the cycle length (0 unless cyclic).</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static (IReadOnlyList<long> Terms, AliquotEnding Ending, int Period) Trace(long start, int maxSteps)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxSteps, 1);
        var terms = new List<long> { start };
        var seen = new Dictionary<long, int> { [start] = 0 };
        for (var step = 0; step < maxSteps; step++)
        {
            var next = ProperDivisorSum(terms[^1]);
            if (seen.TryGetValue(next, out var first))
            {
                var period = terms.Count - first;
                return (terms, first > 0 ? AliquotEnding.JoinsCycle : period switch { 1 => AliquotEnding.Perfect, 2 => AliquotEnding.Amicable, _ => AliquotEnding.Sociable }, period);
            }

            terms.Add(next);
            seen[next] = terms.Count - 1;
            if (next == 0)
            {
                return (terms, AliquotEnding.Terminates, 0);
            }

            if (next > Limit)
            {
                return (terms, AliquotEnding.Escapes, 0);
            }
        }

        return (terms, AliquotEnding.Unfinished, 0);
    }
}
