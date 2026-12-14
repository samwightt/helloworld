using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class GroupComparisonTests
{
    private static IReadOnlyList<IReadOnlyList<double>> Groups(params double[][] groups) => groups;

    [Fact]
    public void ItSummarisesEachGroup()
    {
        var result = GroupComparison.Compare(Groups([1, 2, 3], [4, 5, 6]));

        Assert.Equal([2.0, 5.0], result.Groups.Select(g => g.Mean));
        Assert.Equal(1.0, result.Groups[0].StandardDeviation, 9);
    }

    [Fact]
    public void TwoGroupsGiveWelchAndAnovaTheSameVerdict()
    {
        var result = GroupComparison.Compare(Groups([5.1, 4.9, 5.0, 5.2, 4.8], [6.0, 6.2, 5.9, 6.1, 6.3]));

        Assert.NotNull(result.Welch);
        Assert.True(result.Welch!.Value.PValue < 0.001);
        Assert.True(result.FPValue < 0.001);
        Assert.Equal(result.Welch.Value.T * result.Welch.Value.T, result.F, 6);
    }

    [Fact]
    public void ThreeGroupsHaveNoWelchTest()
    {
        var result = GroupComparison.Compare(Groups([1, 2, 3], [2, 3, 4], [3, 4, 5]));

        Assert.Null(result.Welch);
        Assert.Equal((2, 6), result.FDegrees);
        Assert.Equal(3.0, result.F, 9);
        Assert.InRange(result.FPValue, 0.12, 0.13);
    }

    [Fact]
    public void IdenticalGroupsExplainNothing()
    {
        var result = GroupComparison.Compare(Groups([1, 2, 3], [1, 2, 3]));

        Assert.Equal(0, result.F, 12);
        Assert.Equal(0, result.EtaSquared, 12);
        Assert.InRange(result.FPValue, 0.999, 1.001);
    }

    [Fact]
    public void GroupsWithNoSpreadButDifferentMeansAreCertain()
    {
        var result = GroupComparison.Compare(Groups([1, 1], [2, 2]));

        Assert.Equal(0, result.FPValue);
        Assert.Null(result.Welch);
    }

    [Fact]
    public void ParseGroupsReadsOneGroupPerLineAndSkipsComments()
    {
        var groups = GroupComparison.ParseGroups("# heights\n1 2 3\n\n4, 5\n");

        Assert.Equal([3, 2], groups.Select(g => g.Count));
    }

    [Fact]
    public void TooLittleDataIsRefused()
    {
        Assert.Throws<ArgumentException>(() => GroupComparison.Compare(Groups([1, 2])));
        Assert.Throws<ArgumentException>(() => GroupComparison.Compare(Groups([1, 2], [3])));
    }
}
