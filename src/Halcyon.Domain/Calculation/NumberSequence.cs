using System.Numerics;

namespace Halcyon.Domain.Calculation;

/// <summary>The integer sequences the application can list.</summary>
internal enum SequenceKind
{
    /// <summary>0, 1, 1, 2, 3, 5, 8, ...</summary>
    Fibonacci,

    /// <summary>2, 1, 3, 4, 7, 11, ...</summary>
    Lucas,

    /// <summary>2, 3, 5, 7, 11, ...</summary>
    Primes,

    /// <summary>1, 3, 6, 10, 15, ...</summary>
    Triangular,

    /// <summary>1, 4, 9, 16, ...</summary>
    Squares,

    /// <summary>1, 1, 2, 6, 24, ...</summary>
    Factorial,

    /// <summary>1, 1, 2, 5, 14, 42, ...</summary>
    Catalan,

    /// <summary>The hailstone numbers: from a starting value, halve evens and triple-plus-one odds until 1.</summary>
    Collatz,
}

/// <summary>Generates terms of well-known integer sequences, exactly (arbitrarily large values are kept whole).</summary>
internal static class NumberSequence
{
    /// <summary>The most terms that can be asked for.</summary>
    public const int MaximumCount = 500;

    /// <summary>The most terms to skip.</summary>
    public const int MaximumSkip = 2000;

    /// <summary>The largest Collatz starting value.</summary>
    public const long MaximumCollatzStart = int.MaxValue;

    /// <summary>Lists terms of a sequence.</summary>
    /// <param name="kind">Which sequence.</param>
    /// <param name="count">How many terms, 1 to <see cref="MaximumCount" />; for <see cref="SequenceKind.Collatz" /> the chain stops early at 1.</param>
    /// <param name="start">For most sequences how many terms to skip, 0 to <see cref="MaximumSkip" />; for <see cref="SequenceKind.Collatz" /> the starting value, 1 to <see cref="MaximumCollatzStart" />.</param>
    /// <returns>The terms in order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range or <paramref name="kind" /> is unknown.</exception>
    public static IReadOnlyList<BigInteger> Terms(SequenceKind kind, int count, long start)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MaximumCount);
        if (kind == SequenceKind.Collatz)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(start, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(start, MaximumCollatzStart);
            return Collatz(count, start);
        }

        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(start, MaximumSkip);
        return Enumerable.Range(0, count + (int)start).Zip(Stream(kind)).Select(pair => pair.Second).Skip((int)start).Take(count).ToArray();
    }

    private static IEnumerable<BigInteger> Stream(SequenceKind kind) => kind switch
    {
        SequenceKind.Fibonacci => Recurrence(0, 1),
        SequenceKind.Lucas => Recurrence(2, 1),
        SequenceKind.Primes => Primes(),
        SequenceKind.Triangular => Naturals().Select(n => n * (n + 1) / 2),
        SequenceKind.Squares => Naturals().Select(n => n * n),
        SequenceKind.Factorial => Factorials(),
        SequenceKind.Catalan => Catalans(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown sequence."),
    };

    private static IEnumerable<BigInteger> Naturals()
    {
        for (BigInteger n = 1; ; n++)
        {
            yield return n;
        }
    }

    private static IEnumerable<BigInteger> Recurrence(BigInteger first, BigInteger second)
    {
        while (true)
        {
            yield return first;
            (first, second) = (second, first + second);
        }
    }

    private static IEnumerable<BigInteger> Factorials()
    {
        BigInteger value = 1;
        for (BigInteger n = 1; ; n++)
        {
            yield return value;
            value *= n;
        }
    }

    private static IEnumerable<BigInteger> Catalans()
    {
        BigInteger value = 1;
        for (BigInteger n = 0; ; n++)
        {
            yield return value;
            value = value * 2 * (2 * n + 1) / (n + 2);
        }
    }

    private static IEnumerable<BigInteger> Primes()
    {
        var found = new List<long>();
        for (long candidate = 2; ; candidate++)
        {
            if (found.TakeWhile(prime => prime * prime <= candidate).All(prime => candidate % prime != 0))
            {
                found.Add(candidate);
                yield return candidate;
            }
        }
    }

    private static IReadOnlyList<BigInteger> Collatz(int count, long start)
    {
        var chain = new List<BigInteger>();
        var value = (BigInteger)start;
        while (chain.Count < count)
        {
            chain.Add(value);
            if (value == 1)
            {
                break;
            }

            value = value.IsEven ? value / 2 : value * 3 + 1;
        }

        return chain;
    }
}
