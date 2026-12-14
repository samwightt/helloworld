using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Tests.Domain.Calculation.Signals;

public class ChangePointDetectorTests
{
    private static double[] Steps(params (int Count, double Level)[] runs)
    {
        var random = new Random(4);
        return runs.SelectMany(run => Enumerable.Range(0, run.Count).Select(_ => run.Level + (random.NextDouble() - 0.5) * 0.4)).ToArray();
    }

    [Fact]
    public void ItFindsTwoLevelShifts()
    {
        var segments = ChangePointDetector.Detect(Steps((20, 0), (25, 5), (15, 1)));

        Assert.Equal([0, 20, 45], segments.Select(s => s.Start));
        Assert.Equal(60, segments.Sum(s => s.Length));
        Assert.InRange(segments[1].Mean, 4.9, 5.1);
    }

    [Fact]
    public void NoiseAloneHasNoChange() => Assert.Single(ChangePointDetector.Detect(Steps((60, 3))));

    [Fact]
    public void HighSensitivityCanBeTurnedUpToIgnoreSteps()
    {
        var values = Steps((20, 0), (20, 0.5));

        Assert.Single(ChangePointDetector.Detect(values, 3, 1000));
        Assert.Equal(2, ChangePointDetector.Detect(values, 3, 1).Count);
    }

    [Fact]
    public void TheMinimumSegmentLengthIsRespected()
    {
        var segments = ChangePointDetector.Detect(Steps((4, 0), (30, 9)), 6);

        Assert.All(segments, s => Assert.True(s.Length >= 6));
    }

    [Theory]
    [InlineData(1, 1.0)]
    [InlineData(3, 0.0)]
    public void BadOptionsAreRefused(int minSegment, double sensitivity) => Assert.Throws<ArgumentException>(() => ChangePointDetector.Detect(new double[10], minSegment, sensitivity));

    [Fact]
    public void ShortSeriesAreRefused() => Assert.Throws<ArgumentException>(() => ChangePointDetector.Detect([1, 2, 3]));
}
