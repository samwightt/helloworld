using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class ReactionDiffusionTests
{
    private static ReactionDiffusion Field(double feed = 0.0545, double kill = 0.062, int seed = 1, int width = 40, int height = 20) => ReactionDiffusion.Seed(width, height, feed, kill, new Random(seed));

    [Fact]
    public void ItStartsWithASmallPatchOfV()
    {
        var field = Field();

        Assert.InRange(field.Coverage, 0.05, 0.08);
        Assert.InRange(field.V(10, 20), 0.25, 0.27);
        Assert.Equal(0, field.V(0, 0));
    }

    [Fact]
    public void AHighKillRateWipesOutTheChemical()
    {
        var field = Field(0.01, 0.07);

        field.Run(3000);

        Assert.True(field.PeakV < 0.01);
    }

    [Fact]
    public void ACoralRecipeSpreadsThePatchAcrossTheField()
    {
        var field = Field();
        var before = field.Coverage;

        field.Run(3000);

        Assert.True(field.Coverage > before * 4);
    }

    [Fact]
    public void ConcentrationsStayBetweenZeroAndOne()
    {
        var field = Field(0.078, 0.061);

        field.Run(1500);

        Assert.All(Enumerable.Range(0, 20).SelectMany(r => Enumerable.Range(0, 40).Select(c => field.V(r, c))), value => Assert.InRange(value, 0, 1));
    }

    [Fact]
    public void DifferentRecipesGrowDifferentPatterns()
    {
        var spots = Field(0.035, 0.065);
        var coral = Field(0.0545, 0.062);
        spots.Run(2500);
        coral.Run(2500);

        Assert.NotEqual(spots.Render(), coral.Render());
        Assert.NotEqual(spots.Coverage, coral.Coverage);
    }

    [Fact]
    public void TheSameSeedGivesTheSameFieldAndAnotherDoesNot()
    {
        var first = Field(seed: 3);
        var second = Field(seed: 3);
        var other = Field(seed: 4);
        first.Run(500);
        second.Run(500);
        other.Run(500);

        Assert.Equal(first.Render(), second.Render());
        Assert.NotEqual(first.MeanV, other.MeanV);
    }

    [Fact]
    public void ZeroStepsChangeNothing()
    {
        var field = Field();
        var before = field.Render();

        field.Run(0);

        Assert.Equal(before, field.Render());
    }

    [Fact]
    public void RenderDrawsOneLinePerRowNoWiderThanTheField()
    {
        var field = Field();
        field.Run(800);

        var lines = field.Render();

        Assert.Equal(20, lines.Count);
        Assert.All(lines, line => Assert.True(line.Length <= 40));
        Assert.Contains(lines, line => line.Contains('@'));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Field(width: 11));
        Assert.Throws<ArgumentOutOfRangeException>(() => Field(height: 201));
        Assert.Throws<ArgumentOutOfRangeException>(() => Field(feed: -0.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Field(feed: 0.2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Field(kill: 0.2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Field().Run(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Field().Run(100_001));
    }
}
