using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class MazeSolverTests
{
    [Fact]
    public void ItMarksTheShortestRouteBetweenTheGaps()
    {
        const string maze = "# ###\n#   #\n### #\n#   #\n# ###";

        Assert.Equal("#.###\n#...#\n###.#\n#...#\n#.###", MazeSolver.Solve(maze));
    }

    [Fact]
    public void ItChoosesTheShorterOfTwoRoutes()
    {
        const string maze = "# #####\n#     #\n# ### #\n# # # #\n# #   #\n#     #\n##### #";

        var solved = MazeSolver.Solve(maze)!;

        Assert.True(solved.Count(c => c == '.') == 11);
    }

    [Fact]
    public void ItMatchesTheSolutionTheMazeGeneratorDraws()
    {
        var maze = Maze.Create(8, 6, new Random(3));

        Assert.Equal(maze.Render(true).TrimEnd(), MazeSolver.Solve(maze.Render(false)));
    }

    [Fact]
    public void ShortLinesAreTreatedAsWalls() =>
        Assert.NotNull(MazeSolver.Solve("# #\n# #\n# #"));

    [Fact]
    public void DisconnectedGapsHaveNoRoute() => Assert.Null(MazeSolver.Solve("# #\n###\n# #"));

    [Theory]
    [InlineData("")]
    [InlineData("###\n###")]
    [InlineData("# #\n###\n###\n")]
    public void MazesWithoutTwoGapsAreRejected(string drawing) => Assert.Throws<FormatException>(() => MazeSolver.Solve(drawing));
}
