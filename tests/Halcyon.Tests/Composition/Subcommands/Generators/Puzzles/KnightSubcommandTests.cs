using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class KnightSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new KnightSubcommand(), args);

    [Fact]
    public void ItNumbersAnEightByEightBoardFromTheBottomLeftByDefault()
    {
        var (code, output, _) = Run();

        Assert.Equal(ExitCode.Success, code);
        var rows = output.TrimEnd().Split(Environment.NewLine);
        Assert.Equal(8, rows.Length);
        Assert.Equal(" 1", rows[^1][..2]);
        Assert.Equal(64, rows.SelectMany(row => row.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Select(int.Parse).Max());
    }

    [Fact]
    public void StartPlacesTheFirstMoveOnTheNamedSquare()
    {
        var rows = Run("--size", "5", "--start", "c3").Out.TrimEnd().Split(Environment.NewLine);

        Assert.Equal(" 1", rows[2].Split(' ', StringSplitOptions.RemoveEmptyEntries)[2].PadLeft(2));
    }

    [Fact]
    public void ABoardWithNoTourFails()
    {
        var (code, _, error) = Run("--size", "4");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no knight's tour", error);
    }

    [Theory]
    [InlineData("--size", "0")]
    [InlineData("--size", "17")]
    [InlineData("--start", "z9")]
    [InlineData("--start", "a")]
    [InlineData("--size", "5", "--start", "f1")]
    [InlineData("extra")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
