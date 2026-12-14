using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class TowersOfHanoiTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 7)]
    [InlineData(10, 1023)]
    public void TheSolutionIsTheShortestPossible(int disks, int expected)
    {
        Assert.Equal(expected, TowersOfHanoi.MoveCount(disks));
        Assert.Equal(expected, TowersOfHanoi.Solve(disks).Count);
    }

    [Fact]
    public void ReplayingTheSolutionNeverBreaksTheRulesAndMovesTheTower()
    {
        var pegs = new List<int>[] { [5, 4, 3, 2, 1], [], [] };
        foreach (var move in TowersOfHanoi.Solve(5))
        {
            var disk = pegs[move.From][^1];
            Assert.Equal(move.Disk, disk);
            Assert.True(pegs[move.To].Count == 0 || pegs[move.To][^1] > disk);
            pegs[move.From].RemoveAt(pegs[move.From].Count - 1);
            pegs[move.To].Add(disk);
        }

        Assert.Equal([5, 4, 3, 2, 1], pegs[2]);
    }

    [Fact]
    public void PositionPlaysTheFirstMoves()
    {
        var position = TowersOfHanoi.Position(2, 1);

        Assert.Equal([2], position[0]);
        Assert.Equal([1], position[1]);
        Assert.Empty(position[2]);
    }

    [Fact]
    public void RenderDrawsTheBars() =>
        Assert.Equal(" ===    |     |\n=====   |     |\n----- ----- -----\n  A     B     C", TowersOfHanoi.Render(TowersOfHanoi.Position(2, 0), 2));

    [Theory]
    [InlineData(0)]
    [InlineData(17)]
    public void DiskCountsAreBounded(int disks) => Assert.Throws<ArgumentOutOfRangeException>(() => TowersOfHanoi.Solve(disks));

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void StepsAreBounded(int steps) => Assert.Throws<ArgumentOutOfRangeException>(() => TowersOfHanoi.Position(2, steps));
}
