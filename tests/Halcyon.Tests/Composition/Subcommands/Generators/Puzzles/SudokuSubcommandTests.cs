using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class SudokuSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new SudokuSubcommand(), args);

    [Fact]
    public void ItPrintsAnElevenLineGridReproducibly()
    {
        var (code, output, _) = Run("--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(11, output.TrimEnd().Split('\n').Length);
        Assert.Equal(output, Run("--seed", "1").Out);
    }

    [Fact]
    public void CluesSetTheNumberOfGivenDigits() =>
        Assert.Equal(45, Run("--seed", "2", "--clues", "45").Out.Count(char.IsDigit));

    [Fact]
    public void SolutionAddsTheSolvedGrid()
    {
        var output = Run("--seed", "1", "--solution").Out;

        Assert.Equal(23, output.TrimEnd().Split('\n').Length);
        Assert.DoesNotContain('.', output.Split("\n\n")[1]);
    }

    [Theory]
    [InlineData("--clues 21")]
    [InlineData("--clues 82")]
    [InlineData("--clues x")]
    [InlineData("--seed x")]
    [InlineData("extra")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon sudoku", error);
    }
}
