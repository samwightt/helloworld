using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class PrincipalComponentsTests
{
    [Fact]
    public void PerfectlyCorrelatedColumnsPutAllTheVarianceInOneComponent()
    {
        var result = PrincipalComponents.Analyse("1 2\n2 4\n3 6\n4 8\n5 10", false);

        Assert.Equal(1, result.Components[0].Share, 9);
        Assert.Equal(0, result.Components[1].Share, 9);
        Assert.Equal(1 / Math.Sqrt(5), result.Components[0].Loadings[0], 9);
        Assert.Equal(2 / Math.Sqrt(5), result.Components[0].Loadings[1], 9);
    }

    [Fact]
    public void IndependentEqualColumnsSplitTheVarianceEvenlyWhenStandardised()
    {
        var result = PrincipalComponents.Analyse("1 1\n2 -1\n3 1\n4 -1", true);

        Assert.All(result.Components, component => Assert.InRange(component.Share, 0.1, 0.9));
        Assert.Equal(1, result.Components.Sum(component => component.Share), 9);
    }

    [Fact]
    public void SharesAreSortedAndLoadingsAreUnitVectors()
    {
        var result = PrincipalComponents.Analyse("1 5 2\n2 3 8\n3 9 1\n4 2 7\n5 6 3\n6 1 9", false);

        Assert.Equal(result.Components.OrderByDescending(c => c.Share).Select(c => c.Share), result.Components.Select(c => c.Share));
        Assert.All(result.Components, component => Assert.Equal(1, component.Loadings.Sum(l => l * l), 9));
    }

    [Fact]
    public void LoadingsAreOrthogonal()
    {
        var result = PrincipalComponents.Analyse("1 5 2\n2 3 8\n3 9 1\n4 2 7\n5 6 3\n6 1 9", false);

        Assert.Equal(0, result.Components[0].Loadings.Zip(result.Components[1].Loadings, (a, b) => a * b).Sum(), 9);
    }

    [Fact]
    public void AHeaderNamesTheColumnsOtherwiseTheyAreNumbered()
    {
        Assert.Equal(["x", "y"], PrincipalComponents.Analyse("x y\n1 2\n3 5\n4 4", false).Columns);
        Assert.Equal(["c1", "c2"], PrincipalComponents.Analyse("1,2\n3,5\n4,4", false).Columns);
    }

    [Fact]
    public void ScoresProjectTheCentredRowsAndAreCentred()
    {
        var scores = PrincipalComponents.Analyse("1 2\n2 4\n3 6\n4 8\n5 10", false).Scores(1);

        Assert.Equal(5, scores.Count);
        Assert.Equal(0, scores.Sum(row => row[0]), 9);
        Assert.Equal(Math.Sqrt(5) * 4, Math.Abs(scores[0][0] - scores[4][0]), 9);
    }

    [Fact]
    public void AConstantColumnDoesNotBreakStandardising()
    {
        var result = PrincipalComponents.Analyse("1 7\n2 7\n3 7", true);

        Assert.Equal(1, result.Components[0].Share, 9);
    }

    [Fact]
    public void BadScoreCountsAreRefused()
    {
        var result = PrincipalComponents.Analyse("1 2\n2 4\n3 7", false);

        Assert.Throws<ArgumentOutOfRangeException>(() => result.Scores(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => result.Scores(3));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1 2\n")]
    [InlineData("1\n2\n3\n")]
    [InlineData("1 2\n3\n")]
    [InlineData("1 2\n3 x\n")]
    [InlineData("a b c\n1 2\n3 4\n")]
    public void MalformedTablesAreRefused(string text) => Assert.Throws<FormatException>(() => PrincipalComponents.Analyse(text, false));
}
