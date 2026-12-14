namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The outcome of a permutation test.</summary>
/// <param name="Observed">The observed difference in means (first minus second).</param>
/// <param name="PValue">The two-sided p-value: the share of random relabellings (counting the observed one) at least as extreme as the observed difference.</param>
/// <param name="Permutations">How many random relabellings were drawn.</param>
/// <param name="NullLow">The 2.5th percentile of the differences when the labels are meaningless.</param>
/// <param name="NullHigh">The 97.5th percentile of the differences when the labels are meaningless.</param>
internal sealed record PermutationResult(double Observed, double PValue, int Permutations, double NullLow, double NullHigh);

/// <summary>A permutation test: asks how often shuffling the group labels produces a difference in means as large as the one observed, with no distributional assumptions at all.</summary>
internal static class PermutationTest
{
    /// <summary>The fewest permutations.</summary>
    public const int LeastPermutations = 100;

    /// <summary>The most permutations.</summary>
    public const int MostPermutations = 200_000;

    /// <summary>Compares two samples.</summary>
    /// <param name="first">The first sample (at least 2 values).</param>
    /// <param name="second">The second sample (at least 2 values).</param>
    /// <param name="permutations">How many shuffles to draw.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">A sample is too small.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="permutations" /> is out of range.</exception>
    public static PermutationResult Run(IReadOnlyList<double> first, IReadOnlyList<double> second, int permutations, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(permutations, LeastPermutations);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(permutations, MostPermutations);
        if (first.Count < 2 || second.Count < 2)
        {
            throw new ArgumentException("Each sample needs at least 2 values.");
        }

        var pool = first.Concat(second).ToArray();
        var n1 = first.Count;
        var total = pool.Sum();
        var observed = first.Average() - second.Average();
        var differences = new double[permutations];
        var extreme = 0;
        for (var i = 0; i < permutations; i++)
        {
            for (var k = 0; k < n1; k++)
            {
                var pick = random.Next(k, pool.Length);
                (pool[k], pool[pick]) = (pool[pick], pool[k]);
            }

            var sum = 0.0;
            for (var k = 0; k < n1; k++)
            {
                sum += pool[k];
            }

            var difference = (sum / n1) - ((total - sum) / (pool.Length - n1));
            differences[i] = difference;
            if (Math.Abs(difference) >= Math.Abs(observed) - (1e-12 * Math.Max(1, Math.Abs(observed))))
            {
                extreme++;
            }
        }

        Array.Sort(differences);
        return new PermutationResult(observed, (extreme + 1.0) / (permutations + 1), permutations, Quantiles.Of(differences, 0.025), Quantiles.Of(differences, 0.975));
    }
}
