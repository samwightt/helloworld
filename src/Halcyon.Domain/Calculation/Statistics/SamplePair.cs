namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>Two samples to be compared, read from text with one sample per line. Shared by every two-sample test so they validate their input the same way.</summary>
/// <param name="First">The first sample.</param>
/// <param name="Second">The second sample.</param>
internal sealed record SamplePair(IReadOnlyList<double> First, IReadOnlyList<double> Second)
{
    /// <summary>Reads exactly two samples, one per line; blank and <c>#</c> lines are ignored.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The two samples.</returns>
    /// <exception cref="FormatException">A value is not a number.</exception>
    /// <exception cref="ArgumentException">There are not exactly two samples, or a line has no or too many values.</exception>
    public static SamplePair Parse(string text)
    {
        var samples = GroupComparison.ParseGroups(text);
        return samples.Count == 2
            ? new SamplePair(samples[0], samples[1])
            : throw new ArgumentException($"Give 2 lines of numbers, not {samples.Count}.");
    }
}
