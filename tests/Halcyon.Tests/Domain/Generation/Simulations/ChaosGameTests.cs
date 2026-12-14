using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class ChaosGameTests
{
    private static ChaosGame Play(int sides = 3, int ratio = 50, int points = 5000, bool noRepeat = false, int seed = 1) =>
        ChaosGame.Play(sides, ratio, points, 41, 20, noRepeat, new Random(seed));

    [Fact]
    public void ItIsRepeatableForASeed() => Assert.Equal(Play(seed: 3).Render(), Play(seed: 3).Render());

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(5000)]
    public void EveryPointIsCounted(int points) => Assert.Equal(points, Play(points: points).Visits.Cast<int>().Sum());

    [Fact]
    public void TheSierpinskiTriangleLeavesItsCentreEmptyAndReachesItsCorners()
    {
        var visits = Play(points: 20_000).Visits;
        int Row(int y) => Enumerable.Range(0, 41).Sum(x => visits[y, x]);

        Assert.Equal(0, visits[9, 20] + visits[10, 20]);
        Assert.True(Row(0) + Row(1) > 0, "top corner");
        Assert.True(Row(13) + Row(14) > 0, "bottom edge");
    }

    [Fact]
    public void ASmallRatioStaysNearTheCentre()
    {
        static int Spread(ChaosGame game) => Enumerable.Range(0, 20).Count(y => Enumerable.Range(0, 41).Any(x => game.Visits[y, x] > 0));

        Assert.True(Spread(Play(ratio: 10)) < Spread(Play(ratio: 50)));
    }

    [Fact]
    public void NoRepeatChangesTheFractal() => Assert.NotEqual(Play(5, 60).Render(), Play(5, 60, noRepeat: true).Render());

    [Fact]
    public void RenderUsesSpacesAndShades()
    {
        var text = string.Concat(Play().Render());

        Assert.All(text, c => Assert.Contains(c, " .:+*#@"));
        Assert.Contains(' ', text);
        Assert.True(text.Distinct().Count() > 2);
    }

    [Theory]
    [InlineData(2, 50, 10, 20, 20)]
    [InlineData(9, 50, 10, 20, 20)]
    [InlineData(3, 9, 10, 20, 20)]
    [InlineData(3, 91, 10, 20, 20)]
    [InlineData(3, 50, -1, 20, 20)]
    [InlineData(3, 50, 5_000_001, 20, 20)]
    [InlineData(3, 50, 10, 7, 20)]
    [InlineData(3, 50, 10, 20, 201)]
    public void OutOfRangeArgumentsAreRefused(int sides, int ratio, int points, int width, int height) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ChaosGame.Play(sides, ratio, points, width, height, false, new Random(1)));
}
