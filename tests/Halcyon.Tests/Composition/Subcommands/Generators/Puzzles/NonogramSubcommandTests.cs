using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class NonogramSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new NonogramSubcommand(), args);

    [Fact]
    public void ItMakesABlankPuzzleByDefault()
    {
        var (code, output, _) = Run("--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.DoesNotContain('#', output);
        Assert.Equal(10, output.Split('\n').Count(line => line.Contains('|')));
    }

    [Fact]
    public void SolutionFillsThePictureAndTheSeedRepeatsIt()
    {
        var first = Run("--seed", "5", "--solution").Out;

        Assert.Contains('#', first);
        Assert.Equal(first, Run("--seed", "5", "--solution").Out);
        Assert.Equal(Run("--seed", "5").Out.Split('\n')[0], first.Split('\n')[0]);
    }

    [Fact]
    public void WidthHeightAndDensityShapeThePuzzle()
    {
        var rows = Run("--seed", "1", "--width", "4", "--height", "3", "--density", "100", "--solution").Out.Split('\n').Where(l => l.Contains('|')).ToArray();

        Assert.Equal(3, rows.Length);
        Assert.All(rows, row => Assert.Equal(4, row.Count(c => c == '#')));
    }

    [Theory]
    [InlineData("--width", "1")]
    [InlineData("--height", "31")]
    [InlineData("--density", "101")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void ItRefusesBadArguments(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon nonogram", error);
    }
}
