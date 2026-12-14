using System.Numerics;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Primality testing for large numbers by the deterministic Miller-Rabin test, plus the nearest primes either side of a number.</summary>
internal static class PrimeTest
{
    /// <summary>
    /// The largest number tested. The first thirteen primes as Miller-Rabin witnesses give a proof, not a probability, for every number below
    /// 3,317,044,064,679,887,385,961,981; that number itself is composite yet passes every one of those witnesses, so it is excluded.
    /// </summary>
    public static readonly BigInteger Most = BigInteger.Parse("3317044064679887385961980");

    private static readonly int[] Witnesses = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41];

    /// <summary>Says whether a number is prime.</summary>
    /// <param name="number">0 to <see cref="Most" />.</param>
    /// <returns><see langword="true" /> when it is prime.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number is out of range.</exception>
    public static bool IsPrime(BigInteger number)
    {
        Check(number);
        if (number < 2)
        {
            return false;
        }

        foreach (var witness in Witnesses)
        {
            if (number == witness)
            {
                return true;
            }

            if ((number % witness).IsZero)
            {
                return false;
            }
        }

        var odd = number - 1;
        var twos = 0;
        while (odd.IsEven)
        {
            odd >>= 1;
            twos++;
        }

        return Witnesses.All(witness => PassesRound(number, odd, twos, witness));
    }

    /// <summary>Finds a small factor proving that a number is composite.</summary>
    /// <param name="number">0 to <see cref="Most" />.</param>
    /// <returns>The smallest prime factor below one million, or <see langword="null" /> when the number is prime, below 2, or has no factor that small.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number is out of range.</exception>
    public static int? SmallFactor(BigInteger number)
    {
        Check(number);
        if (number < 4)
        {
            return null;
        }

        for (var candidate = 2; candidate < 1_000_000 && (candidate * (long)candidate) <= number; candidate += candidate == 2 ? 1 : 2)
        {
            if ((number % candidate).IsZero)
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>Finds the smallest prime greater than a number.</summary>
    /// <param name="number">0 up to but not including the largest number that has a larger prime still in range.</param>
    /// <returns>The next prime.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number is out of range, or the next prime would be beyond <see cref="Most" />.</exception>
    public static BigInteger Next(BigInteger number)
    {
        Check(number);
        for (var candidate = number + 1; candidate <= Most; candidate++)
        {
            if (IsPrime(candidate))
            {
                return candidate;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(number), "The next prime is beyond the supported range.");
    }

    /// <summary>Finds the largest prime smaller than a number.</summary>
    /// <param name="number">0 to <see cref="Most" />.</param>
    /// <returns>The previous prime, or <see langword="null" /> when there is none (the number is 2 or less).</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number is out of range.</exception>
    public static BigInteger? Previous(BigInteger number)
    {
        Check(number);
        for (var candidate = number - 1; candidate >= 2; candidate--)
        {
            if (IsPrime(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private static void Check(BigInteger number)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(number);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(number, Most);
    }

    private static bool PassesRound(BigInteger number, BigInteger odd, int twos, int witness)
    {
        var x = BigInteger.ModPow(witness, odd, number);
        if (x.IsOne || x == number - 1)
        {
            return true;
        }

        for (var round = 1; round < twos; round++)
        {
            x = x * x % number;
            if (x == number - 1)
            {
                return true;
            }
        }

        return false;
    }
}
