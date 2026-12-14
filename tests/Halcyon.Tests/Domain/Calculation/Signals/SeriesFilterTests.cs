using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Tests.Domain.Calculation.Signals;

public class SeriesFilterTests
{
    private static IReadOnlyList<double> Apply(double[] values, FilterMethod method, int window = 5, double alpha = 0.3) => SeriesFilter.Apply(values, method, window, alpha);

    [Fact]
    public void ParseReadsNumbersSeparatedByAnything() => Assert.Equal([1.0, -2.5, 3.0, 4.0], SeriesFilter.Parse("1, -2.5\n3\t4"));

    [Fact]
    public void ParseRefusesBadInput()
    {
        Assert.Throws<FormatException>(() => SeriesFilter.Parse("1 two"));
        Assert.Throws<FormatException>(() => SeriesFilter.Parse("1 NaN"));
        Assert.Throws<ArgumentException>(() => SeriesFilter.Parse("  \n"));
        Assert.Throws<ArgumentException>(() => SeriesFilter.Parse(string.Join(' ', Enumerable.Repeat("1", 100_001))));
    }

    [Fact]
    public void AMovingAverageUsesTheShorterWindowAtTheStart() => Assert.Equal([1.0, 1.5, 2.0, 3.0, 4.0], Apply([1, 2, 3, 4, 5], FilterMethod.MovingAverage, 3));

    [Fact]
    public void AMovingMedianIgnoresASpike() => Assert.Equal([1.0, 1.5, 2.0, 4.0, 5.0, 5.0], Apply([1, 2, 30, 4, 5, 6], FilterMethod.MovingMedian, 3));

    [Fact]
    public void ExponentialSmoothingBlendsInTheNewestValue() => Assert.Equal([1.0, 1.5, 2.25, 3.125], Apply([1, 2, 3, 4], FilterMethod.Exponential, alpha: 0.5));

    [Fact]
    public void AnAlphaOfOneLeavesTheSeriesAlone() => Assert.Equal([3.0, 1.0, 4.0], Apply([3, 1, 4], FilterMethod.Exponential, alpha: 1));

    [Fact]
    public void DifferencesAreOneShorter() => Assert.Equal([2.0, 3.0, -1.0], Apply([1, 3, 6, 5], FilterMethod.Difference));

    [Fact]
    public void CumulativeSumIsTheInverseOfDifference()
    {
        var original = new double[] { 4, 7, 2, 9 };

        var rebuilt = Apply([original[0], .. Apply(original, FilterMethod.Difference)], FilterMethod.CumulativeSum);

        Assert.Equal(original, rebuilt);
    }

    [Fact]
    public void ZScoresHaveZeroMeanAndUnitDeviation()
    {
        var scores = Apply([2, 4, 4, 4, 5, 5, 7, 9], FilterMethod.ZScore);

        Assert.Equal(0, scores.Average(), 12);
        Assert.Equal(1, Math.Sqrt(scores.Average(v => v * v)), 12);
        Assert.Equal(-1.5, scores[0], 12);
    }

    [Fact]
    public void MinMaxRescalesToTheUnitInterval() => Assert.Equal([0.0, 0.5, 1.0], Apply([10, 20, 30], FilterMethod.MinMax));

    [Fact]
    public void AConstantSeriesRescalesToZero()
    {
        Assert.Equal([0.0, 0.0], Apply([5, 5], FilterMethod.MinMax));
        Assert.Equal([0.0, 0.0], Apply([5, 5], FilterMethod.ZScore));
    }

    [Fact]
    public void SmoothingReducesNoise()
    {
        var noisy = SignalSynthesizer.Synthesize([new Tone(0, 0, 0)], Waveform.Sine, 500, 1, 0, 1, new Random(3));

        var smooth = SeriesFilter.Apply(noisy, FilterMethod.MovingAverage, 20).Skip(20);

        Assert.True(smooth.Max(Math.Abs) < noisy.Max(Math.Abs) / 2);
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Apply([1, 2], FilterMethod.MovingAverage, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Apply([1, 2], FilterMethod.MovingAverage, 1002));
        Assert.Throws<ArgumentOutOfRangeException>(() => Apply([1, 2], FilterMethod.Exponential, alpha: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Apply([1, 2], FilterMethod.Exponential, alpha: 1.5));
        Assert.Throws<ArgumentException>(() => Apply([1], FilterMethod.Difference));
        Assert.Throws<ArgumentException>(() => Apply([], FilterMethod.MinMax));
    }
}
