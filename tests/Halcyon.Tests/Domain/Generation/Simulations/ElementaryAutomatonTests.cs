using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class ElementaryAutomatonTests
{
    private static string[] Drawn(int rule, int width, int generations, Random? random = null) =>
        ElementaryAutomaton.Render(ElementaryAutomaton.Run(rule, width, generations, random), '#', '.').Split('\n');

    [Fact]
    public void ASingleCellStartsInTheMiddle() => Assert.Equal("..#..", Drawn(30, 5, 1)[0]);

    [Fact]
    public void Rule90DrawsASierpinskiTriangle() =>
        Assert.Equal(
            ["...#...", "..#.#..", ".#...#.", "#.#.#.#"],
            Drawn(90, 7, 4));

    [Fact]
    public void Rule30StartsChaotically() =>
        Assert.Equal(["....#....", "...###...", "..##..#..", ".##.####."], Drawn(30, 9, 4));

    [Fact]
    public void Rule0KillsEverything() => Assert.Equal(["..#..", "....."], Drawn(0, 5, 2));

    [Fact]
    public void Rule255FillsEverything() => Assert.Equal(["..#..", "#####"], Drawn(255, 5, 2));

    [Fact]
    public void Rule204CopiesTheRow() => Assert.Equal(["..#..", "..#.."], Drawn(204, 5, 2));

    [Fact]
    public void Rule170ShiftsTheRowLeftAndWrapsAround()
    {
        var rows = ElementaryAutomaton.Run(170, 5, 6, null);

        Assert.Equal([2, 1, 0, 4, 3, 2], rows.Select(row => Array.IndexOf(row, true)));
    }

    [Fact]
    public void RowsAreAllTheRequestedWidth() => Assert.All(Drawn(110, 40, 25), row => Assert.Equal(40, row.Length));

    [Fact]
    public void ARandomStartIsRepeatableForASeedAndVariesBetweenSeeds()
    {
        Assert.Equal(Drawn(30, 40, 5, new Random(1)), Drawn(30, 40, 5, new Random(1)));
        Assert.NotEqual(Drawn(30, 40, 5, new Random(1)), Drawn(30, 40, 5, new Random(2)));
    }

    [Fact]
    public void ARandomStartIsNotJustTheMiddleCell() => Assert.True(ElementaryAutomaton.Run(30, 60, 1, new Random(3))[0].Count(cell => cell) > 5);

    [Theory]
    [InlineData(-1, 10, 5)]
    [InlineData(256, 10, 5)]
    [InlineData(30, 4, 5)]
    [InlineData(30, 201, 5)]
    [InlineData(30, 10, 0)]
    [InlineData(30, 10, 201)]
    public void ArgumentsOutsideTheirRangesAreRejected(int rule, int width, int generations) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ElementaryAutomaton.Run(rule, width, generations, null));
}
