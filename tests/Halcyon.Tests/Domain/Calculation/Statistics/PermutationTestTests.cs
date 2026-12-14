using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class PermutationTestTests
{
    [Fact]
    public void SeparatedSamplesAreSignificant()
    {
        var r = PermutationTest.Run([1, 2, 3, 4, 5], [6, 7, 8, 9, 10], 5000, new Random(1));

        Assert.Equal(-5, r.Observed, 9);
        Assert.InRange(r.PValue, 0.003, 0.02);
        Assert.True(r.NullLow > -5 && r.NullHigh < 5);
    }

    [Fact]
    public void SimilarSamplesAreNot()
    {
        var r = PermutationTest.Run([1, 3, 5, 7, 9], [2, 4, 6, 8, 10], 2000, new Random(2));

        Assert.True(r.PValue > 0.5);
    }

    [Fact]
    public void ItAgreesWithTheExactAnswerForATinyCase()
    {
        // 6 values, 3 per group: 20 labellings, the 2 most extreme (and mirror) give p = 2/20.
        var r = PermutationTest.Run([1, 2, 3], [4, 5, 6], 20_000, new Random(3));

        Assert.InRange(r.PValue, 0.08, 0.12);
    }

    [Fact]
    public void ASeedRepeatsTheRun()
    {
        var a = PermutationTest.Run([1, 2, 3, 9], [4, 5, 6, 7], 500, new Random(4));
        var b = PermutationTest.Run([1, 2, 3, 9], [4, 5, 6, 7], 500, new Random(4));

        Assert.Equal(a, b);
    }

    [Fact]
    public void ThePValueIsNeverZero() =>
        Assert.True(PermutationTest.Run([1, 2, 3, 4, 5, 6], [100, 101, 102, 103, 104, 105], 100, new Random(5)).PValue >= 1.0 / 101);

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => PermutationTest.Run([1], [1, 2], 100, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => PermutationTest.Run([1, 2], [3, 4], 99, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => PermutationTest.Run([1, 2], [3, 4], PermutationTest.MostPermutations + 1, new Random(1)));
    }
}
