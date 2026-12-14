using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class UlamSpiralTests
{
    [Fact]
    public void ThreeBy3SpiralMatchesTheDefinition()
    {
        var grid = UlamSpiral.Layout(3);

        Assert.Equal([5L, 4, 3], [grid[0, 0], grid[0, 1], grid[0, 2]]);
        Assert.Equal([6L, 1, 2], [grid[1, 0], grid[1, 1], grid[1, 2]]);
        Assert.Equal([7L, 8, 9], [grid[2, 0], grid[2, 1], grid[2, 2]]);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(31)]
    [InlineData(99)]
    public void EverySizeContainsEachNumberExactlyOnce(int size)
    {
        var grid = UlamSpiral.Layout(size, 7);

        var numbers = grid.Cast<long>().Order().ToList();

        Assert.Equal(Enumerable.Range(7, size * size).Select(number => (long)number), numbers);
    }

    [Fact]
    public void ConsecutiveNumbersAreAlwaysNeighbours()
    {
        const int size = 12;
        var grid = UlamSpiral.Layout(size);
        var positions = new Dictionary<long, (int Row, int Column)>();
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                positions[grid[row, column]] = (row, column);
            }
        }

        for (long number = 1; number < size * size; number++)
        {
            var (a, b) = (positions[number], positions[number + 1]);
            Assert.Equal(1, Math.Abs(a.Row - b.Row) + Math.Abs(a.Column - b.Column));
        }
    }

    [Fact]
    public void RenderMarksPrimes() =>
        Assert.Equal(["# . #", ". . #", "# . ."], UlamSpiral.Render(3, 1, '#', '.'));

    [Fact]
    public void ALargerStartShiftsEverything() => Assert.Equal(101, UlamSpiral.Layout(3, 100)[1, 1] + 1);

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => UlamSpiral.Layout(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => UlamSpiral.Layout(100));
        Assert.Throws<ArgumentOutOfRangeException>(() => UlamSpiral.Layout(5, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => UlamSpiral.Layout(5, UlamSpiral.MostStart + 1));
    }
}
