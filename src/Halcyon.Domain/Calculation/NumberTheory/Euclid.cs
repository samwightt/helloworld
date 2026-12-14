using System.Numerics;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>The Euclidean algorithm: greatest common divisor, least common multiple, the division steps, and Bézout's coefficients.</summary>
internal static class Euclid
{
    /// <summary>One line of the Euclidean algorithm: <c>Dividend = Quotient × Divisor + Remainder</c>.</summary>
    /// <param name="Dividend">The larger number at this step.</param>
    /// <param name="Divisor">The smaller number at this step.</param>
    /// <param name="Quotient">How many times the divisor fits.</param>
    /// <param name="Remainder">What is left over; the algorithm stops when it reaches zero.</param>
    public readonly record struct Step(BigInteger Dividend, BigInteger Divisor, BigInteger Quotient, BigInteger Remainder);

    /// <summary>Gets the greatest common divisor of two positive numbers.</summary>
    /// <param name="a">A positive number.</param>
    /// <param name="b">A positive number.</param>
    /// <returns>The largest number dividing both.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Either number is not positive.</exception>
    public static BigInteger Gcd(BigInteger a, BigInteger b)
    {
        Check(a);
        Check(b);
        return BigInteger.GreatestCommonDivisor(a, b);
    }

    /// <summary>Gets the least common multiple of two positive numbers.</summary>
    /// <param name="a">A positive number.</param>
    /// <param name="b">A positive number.</param>
    /// <returns>The smallest positive number both divide.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Either number is not positive.</exception>
    public static BigInteger Lcm(BigInteger a, BigInteger b) => a / Gcd(a, b) * b;

    /// <summary>Lists the division steps of the Euclidean algorithm.</summary>
    /// <param name="a">A positive number.</param>
    /// <param name="b">A positive number.</param>
    /// <returns>The steps from the larger number down to a zero remainder; the last divisor is the gcd.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Either number is not positive.</exception>
    public static IReadOnlyList<Step> Steps(BigInteger a, BigInteger b)
    {
        Check(a);
        Check(b);
        var (dividend, divisor) = a >= b ? (a, b) : (b, a);
        var steps = new List<Step>();
        while (!divisor.IsZero)
        {
            var quotient = BigInteger.DivRem(dividend, divisor, out var remainder);
            steps.Add(new Step(dividend, divisor, quotient, remainder));
            (dividend, divisor) = (divisor, remainder);
        }

        return steps;
    }

    /// <summary>Finds Bézout's coefficients, whole numbers with <c>a × x + b × y = gcd</c>.</summary>
    /// <param name="a">A positive number.</param>
    /// <param name="b">A positive number.</param>
    /// <returns>The gcd and the coefficients <c>x</c> and <c>y</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Either number is not positive.</exception>
    public static (BigInteger Gcd, BigInteger X, BigInteger Y) Bezout(BigInteger a, BigInteger b)
    {
        Check(a);
        Check(b);
        BigInteger oldR = a, r = b, oldX = 1, x = 0, oldY = 0, y = 1;
        while (!r.IsZero)
        {
            var quotient = oldR / r;
            (oldR, r) = (r, oldR - (quotient * r));
            (oldX, x) = (x, oldX - (quotient * x));
            (oldY, y) = (y, oldY - (quotient * y));
        }

        return (oldR, oldX, oldY);
    }

    private static void Check(BigInteger value) => ArgumentOutOfRangeException.ThrowIfLessThan(value, BigInteger.One);
}
