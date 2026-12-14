using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class LifeTests
{
    private const string Blinker = ".....\n..#..\n..#..\n..#..\n.....";
    private const string Glider = ".#......\n..#.....\n###.....\n........\n........\n........\n........\n........";

    [Fact]
    public void ABlinkerOscillatesWithPeriodTwo()
    {
        var start = Life.Parse(Blinker);
        var next = start.Next();

        Assert.Equal(".....\n.....\n.###.\n.....\n.....", next.Render());
        Assert.Equal(start.Render(), next.Next().Render());
    }

    [Fact]
    public void ABlockIsStable()
    {
        var block = Life.Parse("....\n.##.\n.##.\n....");

        Assert.Equal(block.Render(), block.Next().Render());
        Assert.Equal(4, block.Population);
    }

    [Fact]
    public void AGliderMovesOneCellDiagonallyEveryFourGenerations()
    {
        var life = Life.Parse(Glider);
        for (var i = 0; i < 4; i++)
        {
            life = life.Next();
        }

        Assert.Equal("........\n..#.....\n...#....\n.###....\n........\n........\n........\n........", life.Render());
        Assert.Equal(5, life.Population);
    }

    [Fact]
    public void TheEdgesWrapAround()
    {
        // Three live cells in a column that wraps from the bottom edge to the top: a blinker across the seam.
        var life = Life.Parse(".....\n.....\n.....\n..#..\n..#..").Next();

        Assert.Equal(0, life.Population);
        var seam = Life.Parse("..#..\n.....\n.....\n..#..\n..#..").Next();
        Assert.Equal(".....\n.....\n.....\n.....\n.###.", seam.Render());
    }

    [Fact]
    public void ParsePadsToAtLeastThreeBySizeAndAcceptsOtherLiveCharacters()
    {
        var life = Life.Parse("O*\n#");

        Assert.Equal(3, life.Width);
        Assert.Equal(3, life.Height);
        Assert.Equal(3, life.Population);
        Assert.Equal("##.\n#..\n...", life.Render());
    }

    [Fact]
    public void ParseIgnoresTrailingBlankLinesAndCarriageReturns() =>
        Assert.Equal("#..\n...\n...", Life.Parse("#\r\n\r\n\n").Render());

    [Fact]
    public void RandomStartsFollowTheDensityAndTheSeed()
    {
        Assert.Equal(0, Life.Random(10, 8, 0, new Random(1)).Population);
        Assert.Equal(80, Life.Random(10, 8, 1, new Random(1)).Population);
        Assert.Equal(Life.Random(20, 20, 0.4, new Random(7)).Render(), Life.Random(20, 20, 0.4, new Random(7)).Render());
        Assert.NotEqual(Life.Random(20, 20, 0.4, new Random(7)).Render(), Life.Random(20, 20, 0.4, new Random(8)).Render());
        Assert.Equal(10, Life.Random(10, 8, 0.5, new Random(1)).Width);
        Assert.Equal(8, Life.Random(10, 8, 0.5, new Random(1)).Height);
    }

    [Fact]
    public void ACompletelyFullTorusDiesOfOvercrowding() => Assert.Equal(0, Life.Random(5, 5, 1, new Random(1)).Next().Population);

    [Fact]
    public void BadInputIsRefused()
    {
        Assert.Throws<ArgumentNullException>(() => Life.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => Life.Random(5, 5, 0.5, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Life.Random(2, 5, 0.5, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Life.Random(101, 5, 0.5, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Life.Random(5, 2, 0.5, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Life.Random(5, 101, 0.5, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Life.Random(5, 5, 1.5, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Life.Random(5, 5, double.NaN, new Random(1)));
        Assert.Contains("no rows", Assert.Throws<FormatException>(() => Life.Parse("\n \n")).Message);
        Assert.Contains("the most is 100", Assert.Throws<FormatException>(() => Life.Parse(new string('#', 101))).Message);
    }
}
