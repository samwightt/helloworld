using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class CorrelationTests
{
    private static CorrelationResult Of(params (double, double)[] points) => Correlation.Of(points);

    [Fact]
    public void AStraightLineCorrelatesPerfectly()
    {
        var result = Of((1, 2), (2, 4), (3, 6), (4, 8));

        Assert.Equal(1, result.Pearson.Coefficient);
        Assert.Equal(0, result.Pearson.PValue);
        Assert.Null(result.Low);
    }

    [Fact]
    public void ANegativeLineIsMinusOne() => Assert.Equal(-1, Of((1, 3), (2, 2), (3, 1)).Pearson.Coefficient);

    [Fact]
    public void ACurveIsPerfectForSpearmanButNotPearson()
    {
        var result = Of((1, 1), (2, 4), (3, 9), (4, 16), (5, 25), (6, 100));

        Assert.Equal(1, result.Spearman.Coefficient);
        Assert.True(result.Pearson.Coefficient < 0.99);
    }

    [Fact]
    public void ItMatchesAWorkedExample()
    {
        var result = Of((1, 2), (2, 1), (3, 4), (4, 3), (5, 5));

        Assert.Equal(0.8, result.Pearson.Coefficient, 9);
        Assert.InRange(result.Pearson.PValue, 0.10, 0.11);
        Assert.NotNull(result.Low);
        Assert.True(result.Low < 0.8 && result.High > 0.8);
    }

    [Fact]
    public void UncorrelatedDataIsNotSignificant()
    {
        var result = Of((1, 1), (2, 3), (3, 2), (4, 3), (5, 1));

        Assert.True(Math.Abs(result.Pearson.Coefficient) < 0.2);
        Assert.True(result.Pearson.PValue > 0.5);
    }

    [Fact]
    public void TiedValuesShareTheAverageRank() => Assert.Equal([1.0, 2.5, 2.5, 4.0], Correlation.Ranks([10, 20, 20, 30]));

    [Theory]
    [InlineData(0.05, "none")]
    [InlineData(0.2, "weak positive")]
    [InlineData(-0.4, "moderate negative")]
    [InlineData(0.7, "strong positive")]
    [InlineData(-0.95, "very strong negative")]
    public void StrengthNamesTheBand(double r, string expected) => Assert.Equal(expected, Correlation.Strength(r));

    [Fact]
    public void BadDataIsRefused()
    {
        Assert.Throws<ArgumentException>(() => Of((1, 2), (2, 3)));
        Assert.Throws<ArgumentException>(() => Of((1, 2), (1, 3), (1, 4)));
        Assert.Throws<ArgumentException>(() => Of((1, 5), (2, 5), (3, 5)));
    }
}
