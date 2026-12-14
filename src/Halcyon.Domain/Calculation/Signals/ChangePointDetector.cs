namespace Halcyon.Domain.Calculation.Signals;

/// <summary>Finds the points at which the level of a series shifts, by binary segmentation: the series is split wherever doing so removes more squared error than noise alone would, and each half is searched again.</summary>
internal static class ChangePointDetector
{
    /// <summary>The fewest values worth searching.</summary>
    public const int LeastValues = 6;

    /// <summary>The smallest allowed segment length.</summary>
    public const int LeastSegment = 2;

    /// <summary>A run of values with a steady level.</summary>
    /// <param name="Start">The index of its first value.</param>
    /// <param name="Length">How many values it holds.</param>
    /// <param name="Mean">The average of its values.</param>
    public sealed record Segment(int Start, int Length, double Mean);

    /// <summary>Splits a series into segments of steady level.</summary>
    /// <param name="values">The series.</param>
    /// <param name="minSegment">The shortest segment allowed, at least <see cref="LeastSegment" />.</param>
    /// <param name="sensitivity">A multiplier on the evidence needed for a split; lower finds more changes. Must be positive.</param>
    /// <returns>The segments in order, covering the whole series.</returns>
    /// <exception cref="ArgumentException">The series is too short, or an option is out of range.</exception>
    public static IReadOnlyList<Segment> Detect(IReadOnlyList<double> values, int minSegment = 3, double sensitivity = 1)
    {
        if (values.Count < LeastValues)
        {
            throw new ArgumentException($"Give at least {LeastValues} values to search for changes.");
        }

        if (minSegment < LeastSegment)
        {
            throw new ArgumentException($"The shortest segment must be at least {LeastSegment}.");
        }

        if (sensitivity <= 0 || double.IsNaN(sensitivity))
        {
            throw new ArgumentException("The sensitivity must be positive.");
        }

        var penalty = sensitivity * 2 * Math.Log(values.Count) * NoiseVariance(values);
        var cuts = new List<int> { 0, values.Count };
        Split(values, 0, values.Count, minSegment, penalty, cuts);
        cuts.Sort();
        return cuts.Zip(cuts.Skip(1), (from, to) => new Segment(from, to - from, Mean(values, from, to))).ToList();
    }

    private static void Split(IReadOnlyList<double> values, int from, int to, int minSegment, double penalty, List<int> cuts)
    {
        if (to - from < 2 * minSegment)
        {
            return;
        }

        var whole = Cost(values, from, to);
        var bestCut = -1;
        var bestGain = penalty;
        for (var cut = from + minSegment; cut <= to - minSegment; cut++)
        {
            var gain = whole - Cost(values, from, cut) - Cost(values, cut, to);
            if (gain > bestGain)
            {
                bestGain = gain;
                bestCut = cut;
            }
        }

        if (bestCut < 0)
        {
            return;
        }

        cuts.Add(bestCut);
        Split(values, from, bestCut, minSegment, penalty, cuts);
        Split(values, bestCut, to, minSegment, penalty, cuts);
    }

    private static double Mean(IReadOnlyList<double> values, int from, int to)
    {
        var sum = 0.0;
        for (var i = from; i < to; i++)
        {
            sum += values[i];
        }

        return sum / (to - from);
    }

    private static double Cost(IReadOnlyList<double> values, int from, int to)
    {
        var mean = Mean(values, from, to);
        var cost = 0.0;
        for (var i = from; i < to; i++)
        {
            cost += (values[i] - mean) * (values[i] - mean);
        }

        return cost;
    }

    /// <summary>Estimates the noise variance from the median absolute successive difference, which a few level shifts barely disturb.</summary>
    private static double NoiseVariance(IReadOnlyList<double> values)
    {
        var differences = new List<double>();
        for (var i = 1; i < values.Count; i++)
        {
            differences.Add(Math.Abs(values[i] - values[i - 1]));
        }

        differences.Sort();
        var median = differences[differences.Count / 2];
        var sigma = median / 0.6745 / Math.Sqrt(2);
        return Math.Max(sigma * sigma, 1e-12);
    }
}
