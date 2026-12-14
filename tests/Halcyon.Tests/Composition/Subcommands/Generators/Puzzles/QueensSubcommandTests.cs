using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class QueensSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new QueensSubcommand(), args);

    [Fact]
    public void ItDrawsAnEightQueensSolutionByDefault()
    {
        var (code, output, _) = Run();

        Assert.Equal(ExitCode.Success, code);
        var rows = output.TrimEnd().Split('\n');
        Assert.Equal(8, rows.Length);
        Assert.All(rows, row => Assert.Equal(1, row.Count(c => c == 'Q')));
    }

    [Fact]
    public void SizeAndSolutionChooseTheBoard() =>
        Assert.Equal(". . Q .\nQ . . .\n. . . Q\n. Q . .\n".Replace("\n", Environment.NewLine), Run("--size", "4", "--solution", "2").Out);

    [Fact]
    public void CountReportsEverySolution() => Assert.Equal("92 solutions for 8 queens" + Environment.NewLine, Run("--count").Out);

    [Fact]
    public void ASolutionThatDoesNotExistFails()
    {
        var (code, _, error) = Run("--size", "4", "--solution", "3");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no solution number 3", error);
    }

    [Fact]
    public void ABoardWithNoSolutionsFails() => Assert.Equal(ExitCode.Failure, Run("--size", "3").Code);

    [Theory]
    [InlineData("--size", "0")]
    [InlineData("--size", "13")]
    [InlineData("--solution", "0")]
    [InlineData("--count", "--solution", "1")]
    [InlineData("extra")]
    public void ItRefusesBadArguments(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon queens", error);
    }
}
