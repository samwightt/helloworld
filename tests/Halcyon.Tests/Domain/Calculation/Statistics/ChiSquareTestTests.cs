using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class ChiSquareTestTests
{
    private static ChiSquareResult Run(string table) => ChiSquareTest.Test(ChiSquareTest.Parse(table));

    [Fact]
    public void ItMatchesAWorkedTwoByTwo()
    {
        // Classic example: 20 30 / 30 20, expected 25 each, chi-square 4, df 1, p 0.0455.
        var result = Run("20 30\n30 20");

        Assert.Equal(4, result.ChiSquare, 9);
        Assert.Equal(1, result.Degrees);
        Assert.InRange(result.PValue, 0.0454, 0.0457);
        Assert.Equal(0.2, result.EffectSize, 9);
    }

    [Fact]
    public void ExpectedCountsComeFromTheMargins()
    {
        var result = Run("10 20 30\n20 20 20");

        Assert.Equal([15.0, 20.0, 25.0], result.Expected[0]);
        Assert.Equal([15.0, 20.0, 25.0], result.Expected[1]);
        Assert.Equal(2, result.Degrees);
    }

    [Fact]
    public void IndependentCountsGiveZero()
    {
        var result = Run("10 20\n20 40");

        Assert.Equal(0, result.ChiSquare, 9);
        Assert.Equal(1, result.PValue, 6);
    }

    [Fact]
    public void ASingleRowTestsForAnEvenSpread()
    {
        var result = Run("18 22 20 20 25 15");

        Assert.Equal(2.9, result.ChiSquare, 9);
        Assert.Equal(5, result.Degrees);
        Assert.InRange(result.PValue, 0.70, 0.73);
        Assert.Single(result.Observed);
    }

    [Fact]
    public void ASingleColumnWorksToo()
    {
        var result = Run("18\n22\n20\n20\n25\n15");

        Assert.Equal(2.9, result.ChiSquare, 9);
        Assert.Equal(6, result.Expected.Count);
    }

    [Fact]
    public void ASkewedSpreadIsSignificant() => Assert.True(Run("90 10 10 10").PValue < 0.001);

    [Fact]
    public void SmallExpectedCellsAreCounted() => Assert.Equal(4, Run("1 2\n3 1").SmallExpected);

    [Theory]
    [InlineData(1.0, 1, 0.6826894921)]
    [InlineData(3.841458821, 1, 0.95)]
    [InlineData(9.210340372, 2, 0.99)]
    public void TheChiSquareTailMatchesTables(double chi, double degrees, double lowerTail) =>
        Assert.InRange(1 - TestDistributions.ChiSquareUpperTail(chi, degrees), lowerTail - 1e-6, lowerTail + 1e-6);

    [Fact]
    public void TheGammaFunctionHasFixedEndsAndRefusesBadShapes()
    {
        Assert.Equal(0, TestDistributions.RegularizedGammaP(2, 0));
        Assert.InRange(TestDistributions.RegularizedGammaP(1, 50), 0.999999, 1.0000001);
        Assert.Throws<ArgumentOutOfRangeException>(() => TestDistributions.RegularizedGammaP(0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => TestDistributions.RegularizedGammaP(1, -1));
    }

    [Theory]
    [InlineData("1 -2")]
    [InlineData("")]
    [InlineData("1 x")]
    public void BadTablesAreRefused(string text) => Assert.Throws<FormatException>(() => Run(text));

    [Fact]
    public void ADeadRowIsRefused() => Assert.Throws<ArgumentException>(() => Run("0 0\n3 4"));

    [Fact]
    public void ASingleCellIsRefused() => Assert.Throws<ArgumentException>(() => Run("5"));
}
