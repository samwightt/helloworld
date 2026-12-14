using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class PairwiseComparisonsTests
{
    private static readonly double[][] Groups = [[1, 2, 3, 2, 1.5], [1.2, 2.1, 2.9, 2.2, 1.7], [9, 10, 11, 10, 9.5]];

    [Fact]
    public void ItComparesEveryPairInOrder()
    {
        var result = PairwiseComparisons.Compare(Groups, CorrectionMethod.Holm);

        Assert.Equal([(0, 1), (0, 2), (1, 2)], result.Select(c => (c.First, c.Second)));
    }

    [Fact]
    public void OnlyTheDistantGroupDiffers()
    {
        var result = PairwiseComparisons.Compare(Groups, CorrectionMethod.Holm);

        Assert.True(result[0].Adjusted > 0.5);
        Assert.True(result[1].Adjusted < 0.001);
        Assert.True(result[2].Adjusted < 0.001);
        Assert.True(result[1].Difference < -7);
    }

    [Fact]
    public void AdjustmentNeverLowersAPValue()
    {
        foreach (var method in new[] { CorrectionMethod.Bonferroni, CorrectionMethod.Holm, CorrectionMethod.BenjaminiHochberg })
        {
            Assert.All(PairwiseComparisons.Compare(Groups, method), c => Assert.True(c.Adjusted >= c.PValue));
        }
    }

    [Fact]
    public void ItAgreesWithAStandaloneWelchTest()
    {
        var pair = PairwiseComparisons.Compare([Groups[0], Groups[2]], CorrectionMethod.Bonferroni)[0];
        var welch = TTest.Run([Groups[0], Groups[2]], TTestKind.Welch);

        Assert.Equal(welch.PValue, pair.PValue, 12);
        Assert.Equal(welch.PValue, pair.Adjusted, 12);
        Assert.Equal(welch.Low, pair.Low, 12);
    }

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => PairwiseComparisons.Compare([[1, 2, 3]], CorrectionMethod.Holm));
        Assert.Throws<ArgumentException>(() => PairwiseComparisons.Compare([[1, 2], [3]], CorrectionMethod.Holm));
        Assert.Throws<ArgumentException>(() => PairwiseComparisons.Compare([[2, 2], [3, 3]], CorrectionMethod.Holm));
        Assert.Throws<ArgumentException>(() => PairwiseComparisons.Compare([.. Enumerable.Range(0, 51).Select(i => (IReadOnlyList<double>)[i, i + 1.5, i + 3])], CorrectionMethod.Holm));
    }
}
