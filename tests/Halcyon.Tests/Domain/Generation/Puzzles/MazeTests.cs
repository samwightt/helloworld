using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class MazeTests
{
    private static string[] Lines(Maze maze, bool solution = false) => maze.Render(solution).Split('\n');

    [Theory]
    [InlineData(2, 2, 1)]
    [InlineData(6, 4, 2)]
    [InlineData(15, 9, 3)]
    [InlineData(30, 30, 4)]
    public void ItIsAPerfectMazeWithAnEntranceAndAnExit(int width, int height, int seed)
    {
        var maze = Maze.Create(width, height, new Random(seed));
        var lines = Lines(maze);
        var open = lines.Sum(line => line.Count(c => c == ' '));

        Assert.Equal((2 * height) + 1, lines.Length);
        Assert.Equal(width, maze.Width);
        Assert.Equal(height, maze.Height);
        // A spanning tree of the cells joins them with cells-1 passages, plus the entrance and the exit gaps.
        Assert.Equal((2 * width * height) + 1, open + lines.Sum(line => (2 * width) + 1 - line.Length));
        Assert.Equal(' ', lines[0][1]);
        Assert.Equal(' ', lines[^1][(2 * width) - 1]);
    }

    [Fact]
    public void TheSameSeedMakesTheSameMaze() =>
        Assert.Equal(Maze.Create(10, 10, new Random(9)).Render(false), Maze.Create(10, 10, new Random(9)).Render(false));

    [Fact]
    public void DifferentSeedsMakeDifferentMazes() =>
        Assert.NotEqual(Maze.Create(10, 10, new Random(1)).Render(false), Maze.Create(10, 10, new Random(2)).Render(false));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void TheSolutionLinksTheEntranceToTheExitThroughPassages(int seed)
    {
        var maze = Maze.Create(12, 8, new Random(seed));
        var plain = Lines(maze);
        var solved = Lines(maze, true);

        Assert.Equal('.', solved[0][1]);
        Assert.Equal('.', solved[^1][23]);
        var route = new HashSet<(int, int)>();
        for (var r = 0; r < solved.Length; r++)
        {
            for (var c = 0; c < solved[r].Length; c++)
            {
                if (solved[r][c] == '.')
                {
                    route.Add((r, c));
                    Assert.True(c < plain[r].Length && plain[r][c] == ' ', "the route only crosses passages");
                }
            }
        }

        // The route is a single path: every dot but the two ends touches exactly two others.
        foreach (var (r, c) in route)
        {
            var neighbours = new[] { (r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1) }.Count(route.Contains);
            Assert.Equal((r, c) is (0, 1) || (r, c) == (solved.Length - 1, 23) ? 1 : 2, neighbours);
        }
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => Maze.Create(5, 5, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maze.Create(1, 5, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maze.Create(61, 5, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maze.Create(5, 1, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maze.Create(5, 61, new Random(1)));
    }
}
