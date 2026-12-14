using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class TravellingSalesmanTests
{
    private static TravellingSalesman.Point[] Square() => [new("a", 0, 0), new("b", 2, 2), new("c", 2, 0), new("d", 0, 2)];

    [Fact]
    public void ASquareIsToured()
    {
        var tour = TravellingSalesman.Solve(Square(), true);

        Assert.Equal(8, tour.Length, 6);
        Assert.True(tour.Exact);
        Assert.Equal("a", tour.Order[0].Name);
    }

    [Fact]
    public void AnOpenPathSkipsTheWayBack()
    {
        var tour = TravellingSalesman.Solve(Square(), false);

        Assert.Equal(6, tour.Length, 6);
    }

    [Fact]
    public void OnePointIsAZeroLengthTour()
    {
        var tour = TravellingSalesman.Solve([new("only", 1, 1)], true);

        Assert.Equal(0, tour.Length);
        Assert.Single(tour.Order);
    }

    [Fact]
    public void PointsOnALineAreVisitedInOrderWhenOpen()
    {
        var tour = TravellingSalesman.Solve([new("a", 0, 0), new("b", 3, 0), new("c", 1, 0)], false);

        Assert.Equal(["a", "c", "b"], tour.Order.Select(point => point.Name));
        Assert.Equal(3, tour.Length, 6);
    }

    [Fact]
    public void PointsOnACircleGetTheirPerimeterEvenWhenTooManyForTheExactSolver()
    {
        const int count = 20;
        var shuffled = Enumerable.Range(0, count).OrderBy(index => (index * 7) % count)
            .Select(index => new TravellingSalesman.Point($"p{index}", Math.Cos(2 * Math.PI * index / count), Math.Sin(2 * Math.PI * index / count))).ToList();
        var perimeter = count * 2 * Math.Sin(Math.PI / count);

        var tour = TravellingSalesman.Solve(shuffled, true);

        Assert.False(tour.Exact);
        Assert.Equal(perimeter, tour.Length, 6);
        Assert.Equal(count, tour.Order.Select(point => point.Name).Distinct().Count());
    }

    [Fact]
    public void ParseReadsNameAndCoordinates() => Assert.Equal(new TravellingSalesman.Point("paris", 2.5, -1), TravellingSalesman.Parse("paris:2.5:-1"));

    [Theory]
    [InlineData("a")]
    [InlineData("a:1")]
    [InlineData(":1:2")]
    [InlineData("a:x:2")]
    [InlineData("a:1:NaN")]
    [InlineData("a:1:2:3")]
    public void ParseRefusesBadPoints(string text) => Assert.Throws<FormatException>(() => TravellingSalesman.Parse(text));

    [Fact]
    public void SolveRefusesBadCounts()
    {
        Assert.Throws<ArgumentException>(() => TravellingSalesman.Solve([], true));
        Assert.Throws<ArgumentException>(() => TravellingSalesman.Solve(Enumerable.Repeat(new TravellingSalesman.Point("x", 0, 0), TravellingSalesman.MostPoints + 1).ToList(), true));
    }
}
