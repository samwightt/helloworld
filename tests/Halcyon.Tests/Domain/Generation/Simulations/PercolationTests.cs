using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class PercolationTests
{
    private static Percolation Make(double p, int size = 20, int seed = 1) => Percolation.Generate(size, p, new Random(seed));

    [Fact]
    public void AFullyOpenGridPercolatesAndIsAllWet()
    {
        var grid = Make(1);

        Assert.True(grid.Percolates);
        Assert.Equal(1, grid.WetShare, 12);
        Assert.Equal(1, grid.OpenShare, 12);
        Assert.All(grid.Render(), line => Assert.Equal(new string('#', 20), line));
    }

    [Fact]
    public void AFullyBlockedGridNeverPercolates()
    {
        var grid = Make(0);

        Assert.False(grid.Percolates);
        Assert.Equal(0, grid.WetShare);
        Assert.All(grid.Render(), line => Assert.Equal(new string('.', 20), line));
    }

    [Fact]
    public void TheOpenShareFollowsTheProbability() => Assert.InRange(Make(0.3, 100, 4).OpenShare, 0.27, 0.33);

    [Fact]
    public void WetCellsAreAlwaysOpenAndTheFirstRowsOpenCellsAreWet()
    {
        var lines = Make(0.6, 30, 2).Render();

        Assert.DoesNotContain('o', lines[0]);
        Assert.Equal(30, lines.Count);
        Assert.All(lines, line => Assert.All(line, c => Assert.Contains(c, "#o.")));
    }

    [Fact]
    public void PercolatingMeansTheBottomRowIsWet()
    {
        var grid = Make(0.75, 30, 3);

        Assert.True(grid.Percolates);
        Assert.Contains('#', grid.Render()[^1]);
    }

    [Fact]
    public void ABlockedGridHasNoWetBottomRow()
    {
        var grid = Make(0.3, 30, 3);

        Assert.False(grid.Percolates);
        Assert.DoesNotContain('#', grid.Render()[^1]);
    }

    [Fact]
    public void TheCrossingChanceRisesThroughTheCriticalProbability()
    {
        double Chance(double p) => Percolation.CrossingChance(40, p, 200, new Random(6));

        Assert.True(Chance(0.5) < 0.1);
        Assert.InRange(Chance(Percolation.CriticalProbability), 0.25, 0.75);
        Assert.True(Chance(0.7) > 0.98);
    }

    [Fact]
    public void TheSameSeedGivesTheSameGrid() => Assert.Equal(Make(0.6, 20, 9).Render(), Make(0.6, 20, 9).Render());

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Make(0.5, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => Make(0.5, 201));
        Assert.Throws<ArgumentOutOfRangeException>(() => Make(-0.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Make(1.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Percolation.CrossingChance(10, 0.5, 0, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Percolation.CrossingChance(10, 0.5, 10_001, new Random(1)));
    }
}
