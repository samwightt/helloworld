using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class TerrainTests
{
    private static string[] Rows(Terrain terrain) => terrain.Render().Split('\n');

    [Fact]
    public void ItHasTheRequestedSize()
    {
        var terrain = Terrain.Create(40, 12, 8, 35, 1);

        Assert.Equal(40, terrain.Width);
        Assert.Equal(12, terrain.Height);
        var rows = Rows(terrain);
        Assert.Equal(12, rows.Length);
        Assert.All(rows, row => Assert.Equal(40, row.Length));
    }

    [Fact]
    public void TheSameSeedGivesTheSameMap() =>
        Assert.Equal(Terrain.Create(50, 20, 10, 40, 7).Render(), Terrain.Create(50, 20, 10, 40, 7).Render());

    [Fact]
    public void DifferentSeedsGiveDifferentMaps() =>
        Assert.NotEqual(Terrain.Create(50, 20, 10, 40, 7).Render(), Terrain.Create(50, 20, 10, 40, 8).Render());

    [Fact]
    public void OnlyTheTerrainGlyphsAppear() =>
        Assert.All(Terrain.Create(80, 40, 8, 35, 3).Render().Where(character => character != '\n'), character => Assert.Contains(character, "~-.\"^A*"));

    [Theory]
    [InlineData(10)]
    [InlineData(35)]
    [InlineData(70)]
    public void TheSeaCoversAboutTheRequestedShare(int percent)
    {
        var terrain = Terrain.Create(100, 60, 10, percent, 5);

        var water = terrain.Render().Count(character => character is '~' or '-');

        Assert.InRange(100.0 * water / (100 * 60), percent - 1.0, percent + 1.0);
    }

    [Fact]
    public void ZeroSeaMeansNoWater() => Assert.DoesNotContain(Terrain.Create(60, 30, 10, 0, 2).Render(), character => character is '~' or '-');

    [Fact]
    public void ItHasLandOfSeveralKinds()
    {
        var kinds = Terrain.Create(100, 60, 12, 35, 4).Render().Where(character => character != '\n').Distinct().Count();

        Assert.True(kinds >= 5, $"only {kinds} kinds of terrain");
    }

    [Fact]
    public void NeighbouringCellsChangeGradually()
    {
        var rows = Rows(Terrain.Create(100, 40, 20, 35, 6));
        const string Order = "~-.\"^A*";

        var jumps = rows.Sum(row => row.Zip(row.Skip(1), (left, right) => Math.Abs(Order.IndexOf(left) - Order.IndexOf(right))).Count(difference => difference > 2));

        Assert.True(jumps < 20, $"{jumps} sharp jumps");
    }

    [Theory]
    [InlineData(4, 10, 8, 35)]
    [InlineData(201, 10, 8, 35)]
    [InlineData(10, 4, 8, 35)]
    [InlineData(10, 201, 8, 35)]
    [InlineData(10, 10, 1, 35)]
    [InlineData(10, 10, 65, 35)]
    [InlineData(10, 10, 8, -1)]
    [InlineData(10, 10, 8, 91)]
    public void ArgumentsOutsideTheirRangesAreRejected(int width, int height, int scale, int sea) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Terrain.Create(width, height, scale, sea, 1));

    [Fact]
    public void TheSmallestMapStillWorks() => Assert.Equal(5, Rows(Terrain.Create(5, 5, 2, 90, 1)).Length);
}
