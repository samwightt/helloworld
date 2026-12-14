using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class KruskalWallisTests
{
    [Fact]
    public void SeparatedGroupsAreSignificant()
    {
        var r = KruskalWallis.Test([[1, 2, 3], [4, 5, 6], [7, 8, 9]]);

        Assert.Equal(7.2, r.H, 9);
        Assert.Equal(2, r.Degrees);
        Assert.Equal(Math.Exp(-3.6), r.PValue, 9);
        Assert.Equal(0.9, r.EpsilonSquared, 9);
        Assert.Equal([2.0, 5.0, 8.0], r.Groups.Select(g => g.MeanRank));
        Assert.Equal([2.0, 5.0, 8.0], r.Groups.Select(g => g.Median));
    }

    [Fact]
    public void InterleavedGroupsAreNot()
    {
        var r = KruskalWallis.Test([[1, 4, 7], [2, 5, 8], [3, 6, 9]]);

        Assert.Equal(0.8, r.H, 9);
        Assert.True(r.PValue > 0.6);
    }

    [Fact]
    public void TwoGroupsAgreeWithTheMannWhitneyDirection()
    {
        var kw = KruskalWallis.Test([[1, 2, 3, 4, 5], [6, 7, 8, 9, 10]]);
        var mw = MannWhitney.Test([1, 2, 3, 4, 5], [6, 7, 8, 9, 10]);

        Assert.InRange(kw.PValue, mw.PValue - 0.01, mw.PValue + 0.01);
    }

    [Fact]
    public void TiesAreCorrectedAndOutliersDoNotMatter()
    {
        var plain = KruskalWallis.Test([[1, 2, 2], [3, 4, 5]]);
        var wild = KruskalWallis.Test([[1, 2, 2], [3, 4, 5000]]);

        Assert.Equal(plain.H, wild.H, 12);
    }

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => KruskalWallis.Test([[1, 2, 3]]));
        Assert.Throws<ArgumentException>(() => KruskalWallis.Test([[1, 2], [3]]));
        Assert.Throws<ArgumentException>(() => KruskalWallis.Test([[2, 2], [2, 2]]));
    }
}
