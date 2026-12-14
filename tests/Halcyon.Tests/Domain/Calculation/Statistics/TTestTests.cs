using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class TTestTests
{
    private static IReadOnlyList<double> Five => [1, 2, 3, 4, 5];

    [Fact]
    public void OneSampleMatchesTheTextbook()
    {
        var r = TTest.Run([Five], TTestKind.OneSample, 0);

        Assert.Equal(3, r.Difference, 9);
        Assert.Equal(4.2426, r.T, 3);
        Assert.Equal(4, r.Degrees);
        Assert.Equal(0.0132, r.PValue, 3);
        Assert.Equal(3 - 2.776 * 0.70711, r.Low, 2);
        Assert.Equal(3 + 2.776 * 0.70711, r.High, 2);
    }

    [Fact]
    public void WelchComparesTwoSamples()
    {
        var r = TTest.Run([Five, [3, 4, 5, 6, 7]], TTestKind.Welch);

        Assert.Equal(-2, r.Difference, 9);
        Assert.Equal(-2, r.T, 9);
        Assert.Equal(8, r.Degrees, 9);
        Assert.InRange(r.PValue, 0.0804, 0.0806);
        Assert.Equal(-4.306, r.Low, 2);
        Assert.Equal(0.306, r.High, 2);
        Assert.Equal(-1.265, r.EffectSize, 3);
    }

    [Fact]
    public void PooledMatchesWelchForEqualGroups()
    {
        var pooled = TTest.Run([Five, [3, 4, 5, 6, 7]], TTestKind.Pooled);

        Assert.Equal(-2, pooled.T, 9);
        Assert.Equal(8, pooled.Degrees);
    }

    [Fact]
    public void PairedTestsTheDifferences()
    {
        var r = TTest.Run([[5, 6, 7, 8], [4, 4, 6, 5]], TTestKind.Paired);

        Assert.Equal(1.75, r.Difference, 9);
        Assert.Equal(3, r.Degrees);
        Assert.Equal(3.656, r.T, 2);
        Assert.InRange(r.PValue, 0.03, 0.04);
    }

    [Fact]
    public void ALowerConfidenceGivesANarrowerInterval()
    {
        var wide = TTest.Run([Five], TTestKind.OneSample, 0, 0.99);
        var narrow = TTest.Run([Five], TTestKind.OneSample, 0, 0.8);

        Assert.True(wide.High - wide.Low > narrow.High - narrow.Low);
    }

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => TTest.Run([Five], TTestKind.Welch));
        Assert.Throws<ArgumentException>(() => TTest.Run([Five, Five], TTestKind.OneSample));
        Assert.Throws<ArgumentException>(() => TTest.Run([Five, [1]], TTestKind.Welch));
        Assert.Throws<ArgumentException>(() => TTest.Run([Five, [1, 2]], TTestKind.Paired));
        Assert.Throws<ArgumentException>(() => TTest.Run([[2, 2, 2]], TTestKind.OneSample, 0));
        Assert.Throws<ArgumentException>(() => TTest.Run([Five], TTestKind.OneSample, 0, 1));
    }
}
