using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class MannWhitneyTests
{
    [Fact]
    public void CompletelySeparatedSamplesAreSignificant()
    {
        var r = MannWhitney.Test([1, 2, 3, 4, 5], [6, 7, 8, 9, 10]);

        Assert.Equal(0, r.U);
        Assert.Equal(0, r.ProbabilityOfSuperiority);
        Assert.Equal(-1, r.RankBiserial);
        Assert.True(r.Z < 0);
        Assert.InRange(r.PValue, 0.011, 0.013);
        Assert.Equal(3, r.FirstMedian);
        Assert.Equal(8, r.SecondMedian);
    }

    [Fact]
    public void SwappingTheSamplesFlipsTheDirectionOnly()
    {
        var a = MannWhitney.Test([1, 2, 3, 4, 5], [6, 7, 8, 9, 10]);
        var b = MannWhitney.Test([6, 7, 8, 9, 10], [1, 2, 3, 4, 5]);

        Assert.Equal(a.PValue, b.PValue, 12);
        Assert.Equal(-a.Z, b.Z, 12);
        Assert.Equal(1, b.RankBiserial);
    }

    [Fact]
    public void InterleavedSamplesAreNotSignificant()
    {
        var r = MannWhitney.Test([1, 3, 5, 7, 9], [2, 4, 6, 8, 10]);

        Assert.True(r.PValue > 0.5);
        Assert.Equal(0.4, r.ProbabilityOfSuperiority, 9);
    }

    [Fact]
    public void TiesCountHalf()
    {
        var r = MannWhitney.Test([1, 2, 2], [2, 3, 4]);

        Assert.Equal(1.0 / 9, r.ProbabilityOfSuperiority, 9);
    }

    [Fact]
    public void OutliersDoNotMatterBeyondTheirRank()
    {
        var plain = MannWhitney.Test([1, 2, 3, 4, 5], [6, 7, 8, 9, 10]);
        var wild = MannWhitney.Test([1, 2, 3, 4, 5], [6, 7, 8, 9, 10_000]);

        Assert.Equal(plain.PValue, wild.PValue, 12);
    }

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => MannWhitney.Test([1], [1, 2]));
        Assert.Throws<ArgumentException>(() => MannWhitney.Test([2, 2], [2, 2]));
    }
}
