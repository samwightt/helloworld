using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class MazeSolveSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) =>
        SubcommandTestHost.Run(new MazeSolveSubcommand(), args, input);

    [Fact]
    public void ItMarksTheRouteThroughADrawnMaze()
    {
        var (code, output, _) = Run("# ###\n#   #\n### #\n#   #\n# ###\n");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("#.###\n#...#\n###.#\n#...#\n#.###\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void AMazeWithNoWayThroughFails()
    {
        var (code, _, error) = Run("# #\n###\n# #\n");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no way", error);
    }

    [Fact]
    public void AMazeWithoutGapsIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run("###\n###\n").Code);

    [Fact]
    public void ExtraArgumentsAreUsageErrors() => Assert.Equal(SubcommandCatalog.UsageError, Run("", "--bogus").Code);
}
