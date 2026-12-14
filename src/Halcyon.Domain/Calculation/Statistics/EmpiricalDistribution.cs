namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The distribution of a sample as it stands: look up the value at a percentile, or the percentile a value falls at, with no assumptions about its shape.</summary>
internal sealed class EmpiricalDistribution
{
    /// <summary>The most values accepted.</summary>
    public const int MostValues = 1_000_000;

    private readonly IReadOnlyList<double> sorted;

    private EmpiricalDistribution(IReadOnlyList<double> sorted) => this.sorted = sorted;

    /// <summary>Gets how many values the sample has.</summary>
    public int Count => sorted.Count;

    /// <summary>Gets the smallest value.</summary>
    public double Minimum => sorted[0];

    /// <summary>Gets the largest value.</summary>
    public double Maximum => sorted[^1];

    /// <summary>Builds the distribution of a sample.</summary>
    /// <param name="values">Between 1 and <see cref="MostValues" /> values.</param>
    /// <returns>The distribution.</returns>
    /// <exception cref="ArgumentException">There are no values, or too many, or one is not finite.</exception>
    public static EmpiricalDistribution Of(IReadOnlyList<double> values)
    {
        if (values.Count == 0 || values.Count > MostValues)
        {
            throw new ArgumentException($"Give 1 to {MostValues} values.");
        }

        if (values.Any(v => !double.IsFinite(v)))
        {
            throw new ArgumentException("Every value must be a finite number.");
        }

        return new EmpiricalDistribution([.. values.Order()]);
    }

    /// <summary>Gets the value below which a given share of the sample falls, interpolating between neighbours.</summary>
    /// <param name="share">The share, from 0 (the minimum) to 1 (the maximum).</param>
    /// <returns>The quantile.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="share" /> is outside 0 to 1.</exception>
    public double Quantile(double share)
    {
        if (!(share >= 0 && share <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(share), "The share must be between 0 and 1.");
        }

        return Quantiles.Of(sorted, share);
    }

    /// <summary>Gets the percentile rank of a value: the share of the sample below it, counting values equal to it as half.</summary>
    /// <param name="value">Any number.</param>
    /// <returns>The share, from 0 to 1.</returns>
    /// <exception cref="ArgumentException"><paramref name="value" /> is not a finite number.</exception>
    public double Rank(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentException("The value must be a finite number.");
        }

        var below = LowerBound(value);
        var through = UpperBound(value);
        return (below + ((through - below) / 2.0)) / sorted.Count;
    }

    private int LowerBound(double value)
    {
        int low = 0, high = sorted.Count;
        while (low < high)
        {
            var middle = (low + high) / 2;
            if (sorted[middle] < value)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    private int UpperBound(double value)
    {
        int low = 0, high = sorted.Count;
        while (low < high)
        {
            var middle = (low + high) / 2;
            if (sorted[middle] <= value)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }
}
