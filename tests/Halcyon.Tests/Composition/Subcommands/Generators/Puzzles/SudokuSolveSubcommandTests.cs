using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Puzzles;
using Halcyon.Composition.Subcommands;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class SudokuSolveSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) =>
        SubcommandTestHost.Run(new SudokuSolveSubcommand(), args, input);

    [Fact]
    public void ItSolvesAPuzzleThatWasDrawnByTheSudokuCommand()
    {
        var sudoku = Sudoku.Create(30, new Random(11));

        var (code, output, error) = Run(Sudoku.Render(sudoku.Puzzle));

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(Sudoku.Render(sudoku.Solution) + Environment.NewLine, output);
        Assert.Equal("", error);
    }

    [Fact]
    public void AnAmbiguousPuzzleWarnsUnlessQuiet()
    {
        var empty = new string('.', 81);

        Assert.Contains("more than one solution", Run(empty).Error);
        Assert.Equal("", Run(empty, "--quiet").Error);
    }

    [Fact]
    public void AnImpossiblePuzzleFails()
    {
        var (code, _, error) = Run("12345678." + "........9" + new string('.', 63));

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no solution", error);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("11" + "................................................................................")]
    public void MalformedPuzzlesAreUsageErrors(string input) => Assert.Equal(SubcommandCatalog.UsageError, Run(input).Code);
}
