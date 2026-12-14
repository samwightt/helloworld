using Halcyon.Domain.Generation.Simulations;


namespace Halcyon.Tests.Domain.Generation;

public class LifeFateFinderTests
{
    private const string Blinker = ".....\n.###.\n.....\n.....\n.....";
    private const string Block = ".....\n.##..\n.##..\n.....\n.....";
    private const string Glider = ".#...\n..#..\n###..\n.....\n.....";
    private const string Lonely = ".....\n..#..\n.....\n.....\n.....";

    [Fact]
    public void ABlockIsAStillLife() =>
        Assert.Equal(new LifeFate(LifeOutcome.StillLife, 0, 1, 4), LifeFateFinder.Find(Life.Parse(Block), 50));

    [Fact]
    public void ABlinkerRepeatsEveryTwoGenerations() =>
        Assert.Equal(new LifeFate(LifeOutcome.Cycle, 0, 2, 3), LifeFateFinder.Find(Life.Parse(Blinker), 50));

    [Fact]
    public void AGliderWrapsRoundASmallGrid() =>
        Assert.Equal(new LifeFate(LifeOutcome.Cycle, 0, 20, 5), LifeFateFinder.Find(Life.Parse(Glider), 50));

    [Fact]
    public void ALoneCellDies() =>
        Assert.Equal(new LifeFate(LifeOutcome.Extinct, 1, 0, 0), LifeFateFinder.Find(Life.Parse(Lonely), 50));

    [Fact]
    public void AnEmptyGridIsAlreadyExtinct() =>
        Assert.Equal(LifeOutcome.Extinct, LifeFateFinder.Find(Life.Parse(".....\n.....\n.....\n.....\n....."), 5).Outcome);

    [Fact]
    public void AShortLimitLeavesTheFateUndecided() =>
        Assert.Equal(new LifeFate(LifeOutcome.Undecided, 5, 0, 5), LifeFateFinder.Find(Life.Parse(Glider), 5));

    [Fact]
    public void ANegativeLimitIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LifeFateFinder.Find(Life.Parse(Block), -1));
}
