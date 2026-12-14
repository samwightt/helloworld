using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class SampleSizePlannerTests
{
    [Fact]
    public void TheCommonTenToTwelvePercentCaseNeedsAbout3841PerGroup() => Assert.InRange(SampleSizePlanner.PerGroup(0.1, 0.2, 0.05, 0.8), 3838, 3844);

    [Fact]
    public void ASmallerEffectNeedsFarMoreVisitors() =>
        Assert.True(SampleSizePlanner.PerGroup(0.1, 0.1, 0.05, 0.8) > 3 * SampleSizePlanner.PerGroup(0.1, 0.2, 0.05, 0.8));

    [Fact]
    public void MorePowerOrConfidenceNeedsMoreVisitors()
    {
        var basic = SampleSizePlanner.PerGroup(0.1, 0.2, 0.05, 0.8);

        Assert.True(SampleSizePlanner.PerGroup(0.1, 0.2, 0.05, 0.9) > basic);
        Assert.True(SampleSizePlanner.PerGroup(0.1, 0.2, 0.01, 0.8) > basic);
    }

    [Fact]
    public void ADropIsPlannedLikeAnImprovementOfTheSameSize()
    {
        var down = SampleSizePlanner.PerGroup(0.12, -1.0 / 6, 0.05, 0.8);
        var up = SampleSizePlanner.PerGroup(0.1, 0.2, 0.05, 0.8);

        Assert.InRange(Math.Abs(down - up), 0, 5);
    }

    [Fact]
    public void ThePlannedSampleSizeIsEnoughForTheTestToCallTheLift()
    {
        var n = SampleSizePlanner.PerGroup(0.1, 0.2, 0.05, 0.8);

        Assert.True(ConversionTest.Compare((long)(0.1 * n), n, (long)(0.12 * n), n, 200, new Random(1)).PValue < 0.06);
    }

    [Theory]
    [InlineData(0, 0.2, 0.05, 0.8)]
    [InlineData(1, 0.2, 0.05, 0.8)]
    [InlineData(0.1, 0, 0.05, 0.8)]
    [InlineData(0.1, 20, 0.05, 0.8)]
    [InlineData(0.1, -1, 0.05, 0.8)]
    [InlineData(0.1, 0.2, 0, 0.8)]
    [InlineData(0.1, 0.2, 0.5, 0.8)]
    [InlineData(0.1, 0.2, 0.05, 0.05)]
    [InlineData(0.1, 0.2, 0.05, 1)]
    public void BadArgumentsAreRefused(double baseline, double lift, double alpha, double power) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SampleSizePlanner.PerGroup(baseline, lift, alpha, power));
}
