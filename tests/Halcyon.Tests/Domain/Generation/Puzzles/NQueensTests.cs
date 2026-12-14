using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class NQueensTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 0)]
    [InlineData(3, 0)]
    [InlineData(4, 2)]
    [InlineData(5, 10)]
    [InlineData(6, 4)]
    [InlineData(8, 92)]
    [InlineData(10, 724)]
    public void Count_MatchesTheKnownNumbers(int size, long expected) => Assert.Equal(expected, NQueens.Count(size));

    [Fact]
    public void Solution_IsTheFirstInRowOrder() => Assert.Equal([1, 3, 0, 2], NQueens.Solution(4, 0));

    [Fact]
    public void Solution_FindsLaterOnesAndNullPastTheEnd()
    {
        Assert.Equal([2, 0, 3, 1], NQueens.Solution(4, 1));
        Assert.Null(NQueens.Solution(4, 2));
        Assert.Null(NQueens.Solution(3, 0));
    }

    [Fact]
    public void Solution_HasNoQueensAttackingEachOther()
    {
        var solution = NQueens.Solution(8, 91)!;

        Assert.Equal(8, solution.Distinct().Count());
        for (var a = 0; a < 8; a++)
        {
            for (var b = a + 1; b < 8; b++)
            {
                Assert.NotEqual(b - a, Math.Abs(solution[a] - solution[b]));
            }
        }
    }

    [Fact]
    public void Render_DrawsTheBoard() => Assert.Equal(". Q . .\n. . . Q\nQ . . .\n. . Q .", NQueens.Render([1, 3, 0, 2], 'Q', '.'));

    [Fact]
    public void RejectsBadArguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NQueens.Count(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => NQueens.Count(13));
        Assert.Throws<ArgumentOutOfRangeException>(() => NQueens.Solution(4, -1));
        Assert.Throws<ArgumentNullException>(() => NQueens.Render(null!, 'Q', '.'));
    }
}
