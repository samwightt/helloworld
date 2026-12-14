using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class RandomWalkTests
{
    private static RandomWalk Walk(int steps = 200, bool avoiding = false, int seed = 1) => RandomWalk.Take(steps, avoiding, new Random(seed));

    [Fact]
    public void AWalkStartsAtTheOriginAndTakesTheRequestedSteps()
    {
        var walk = Walk(100);

        Assert.Equal((0, 0), walk.Path[0]);
        Assert.Equal(100, walk.Steps);
        Assert.False(walk.Trapped);
    }

    [Fact]
    public void EveryStepMovesOneCellAlongAnAxis()
    {
        var path = Walk(500).Path;

        for (var i = 1; i < path.Count; i++)
        {
            Assert.Equal(1, Math.Abs(path[i].X - path[i - 1].X) + Math.Abs(path[i].Y - path[i - 1].Y));
        }
    }

    [Fact]
    public void ASelfAvoidingWalkNeverRevisitsACell()
    {
        var walk = Walk(40, true, 4);

        Assert.Equal(walk.Path.Count, walk.Distinct);
    }

    [Fact]
    public void ALongSelfAvoidingWalkEventuallyTrapsItself()
    {
        var trapped = Enumerable.Range(1, 20).Count(seed => Walk(500, true, seed).Trapped);

        Assert.True(trapped > 10);
    }

    [Fact]
    public void ATrappedWalkIsShorterThanRequested()
    {
        var walk = Enumerable.Range(1, 50).Select(seed => Walk(1000, true, seed)).First(w => w.Trapped);

        Assert.True(walk.Steps < 1000);
    }

    [Fact]
    public void ThePlainWalksRootMeanSquareDistanceIsTheSquareRootOfTheSteps()
    {
        var (spread, trapped) = RandomWalk.Spread(400, 1000, false, new Random(5));

        Assert.InRange(spread, 19, 21.5);
        Assert.Equal(0, trapped);
    }

    [Fact]
    public void ASelfAvoidingWalkSpreadsFurtherThanAPlainOne()
    {
        var plain = RandomWalk.Spread(40, 800, false, new Random(2)).RootMeanSquare;
        var avoiding = RandomWalk.Spread(40, 800, true, new Random(2)).RootMeanSquare;

        Assert.True(avoiding > plain * 1.2);
    }

    [Fact]
    public void TheSameSeedGivesTheSameWalk() => Assert.Equal(Walk(100, false, 7).Path, Walk(100, false, 7).Path);

    [Fact]
    public void TheDrawingMarksStartAndEndWithinTheCanvas()
    {
        var lines = Walk(300).Render(60, 20);
        var picture = string.Concat(lines);

        Assert.Equal(20, lines.Count);
        Assert.All(lines, line => Assert.True(line.Length <= 60));
        Assert.Contains('S', picture);
        Assert.Contains('E', picture);
    }

    [Fact]
    public void ASingleStepStillDraws() => Assert.Contains('E', string.Concat(Walk(1).Render(10, 10)));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Walk(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Walk(100_001));
        Assert.Throws<ArgumentOutOfRangeException>(() => RandomWalk.Spread(10, 0, false, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => RandomWalk.Spread(10, 5001, false, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Walk().Render(5, 20));
    }
}
