using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Puzzles;
using Halcyon.Composition.Subcommands;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class NonogramSolveSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) =>
        SubcommandTestHost.Run(new NonogramSolveSubcommand(), args, input);

    [Fact]
    public void ItFillsInAPuzzlePrintedByTheNonogramCommand()
    {
        var puzzle = Nonogram.FromPicture(["#.#.#", "#####", ".#.#.", "..#..", "##.##"]);

        var (code, output, error) = Run(puzzle.Render(false));

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(puzzle.Render(true) + Environment.NewLine, output);
        Assert.Equal("", error);
    }

    [Fact]
    public void AnAmbiguousPuzzleWarnsUnlessQuiet()
    {
        var text = Nonogram.FromPicture(["#.", ".#"]).Render(false);

        Assert.Contains("more than one solution", Run(text).Error);
        Assert.Equal("", Run(text, "--quiet").Error);
    }

    [Fact]
    public void AnImpossiblePuzzleFails()
    {
        // Both clues ask for a row of two, but the second row and column must stay empty.
        var (code, _, error) = Run("     2  0\n  +------\n2 | . .\n0 | . .\n");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no solution", error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("nothing like a puzzle")]
    public void MalformedPuzzlesAreUsageErrors(string input) => Assert.Equal(SubcommandCatalog.UsageError, Run(input).Code);
}
