using System.Numerics;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Solves Pell's equation <c>x² − n·y² = 1</c> through the continued fraction of √n.</summary>
internal static class PellEquation
{
    /// <summary>The largest <c>n</c> accepted.</summary>
    public const int MostN = 1_000_000;

    /// <summary>Finds the smallest solution with <c>y &gt; 0</c>.</summary>
    /// <param name="n">A positive whole number up to <see cref="MostN" /> that is not a perfect square.</param>
    /// <returns>The fundamental solution <c>(x, y)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n" /> is out of range.</exception>
    /// <exception cref="ArgumentException"><paramref name="n" /> is a perfect square, so only trivial solutions exist.</exception>
    public static (BigInteger X, BigInteger Y) Fundamental(int n)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(n, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(n, MostN);
        var (leading, period) = ContinuedFraction.SquareRoot(n);
        if (period.Count == 0)
        {
            throw new ArgumentException($"{n} is a perfect square, so x² − {n}y² = 1 has only the trivial solution.", nameof(n));
        }

        BigInteger previousX = 1, x = leading, previousY = 0, y = 1;
        for (var index = 0; x * x - (n * y * y) != 1; index++)
        {
            var term = period[index % period.Count];
            (previousX, x) = (x, (term * x) + previousX);
            (previousY, y) = (y, (term * y) + previousY);
        }

        return (x, y);
    }

    /// <summary>Lists the first solutions, generated from the fundamental one by powers of <c>x + y√n</c>.</summary>
    /// <param name="n">As for <see cref="Fundamental" />.</param>
    /// <param name="count">How many solutions, at least 1.</param>
    /// <returns>The solutions in increasing order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    /// <exception cref="ArgumentException"><paramref name="n" /> is a perfect square.</exception>
    public static IReadOnlyList<(BigInteger X, BigInteger Y)> Solutions(int n, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        var (x1, y1) = Fundamental(n);
        var solutions = new List<(BigInteger, BigInteger)> { (x1, y1) };
        while (solutions.Count < count)
        {
            var (x, y) = solutions[^1];
            solutions.Add(((x1 * x) + (n * y1 * y), (x1 * y) + (y1 * x)));
        }

        return solutions;
    }
}
